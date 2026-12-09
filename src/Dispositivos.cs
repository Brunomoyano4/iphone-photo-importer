using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ImportarIPhone
{
    // Un teléfono conectado (iPhone o Android)
    public class Telefono
    {
        public string Nombre;    // "Apple iPhone", "Xiaomi 15 Ultra"
        public string Id;        // "05ac-000081200010542800C14932": fabricante + número de serie
        public bool EsApple;
    }

    // Cada teléfono guarda sus fotos en su propia subcarpeta de la carpeta de destino:
    //   Destino\iPhone de Bruno\2025-08\IMG_1234.HEIC
    //   Destino\Xiaomi 15 Ultra\2025-08\IMG_20250804_101500.jpg
    // Qué subcarpeta es de qué teléfono se anota en Destino\.dispositivos.txt (oculto), por número de serie:
    // así no se confunden dos teléfonos con el mismo nombre, y renombrar el teléfono no cambia su carpeta.
    public static class Dispositivos
    {
        // ---------------------------------------------------------------- número de serie

        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        static extern int CM_Locate_DevNodeW(out uint devInst, string deviceId, uint flags);
        [DllImport("cfgmgr32.dll")]
        static extern int CM_Get_Parent(out uint parent, uint devInst, uint flags);
        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        static extern int CM_Get_Device_IDW(uint devInst, StringBuilder buffer, int length, uint flags);

        // ruta: la del teléfono en el Explorador, por ejemplo
        //   \\?\usb#vid_05ac&pid_12a8&mi_00#8&23030908&0&0000#{6ac27878-a6fa-4155-ba85-f98f491d4f33}
        // El iPhone es un dispositivo compuesto: el número de serie está en el dispositivo "padre"
        // (USB\VID_05AC&PID_12A8\000081200010542800C14932). En muchos Android está directamente.
        public static string IdDesdeRuta(string ruta, string nombre)
        {
            try
            {
                var m = Regex.Match(ruta ?? "", @"(usb#[^#]+#[^#]+)#\{", RegexOptions.IgnoreCase);
                if (m.Success)
                {
                    string instancia = m.Groups[1].Value.Replace('#', '\\');
                    string vid = Regex.Match(instancia, @"vid_([0-9a-f]{4})", RegexOptions.IgnoreCase).Groups[1].Value.ToLowerInvariant();
                    uint nodo;
                    if (CM_Locate_DevNodeW(out nodo, instancia, 0) == 0)
                    {
                        for (int nivel = 0; nivel < 4; nivel++)
                        {
                            var sb = new StringBuilder(400);
                            if (CM_Get_Device_IDW(nodo, sb, sb.Capacity, 0) != 0) break;
                            string id = sb.ToString();
                            string ultimo = id.Substring(id.LastIndexOf('\\') + 1);
                            // Los identificadores que inventa Windows llevan "&" (8&23030908&0&0000); un número de serie, no
                            if (id.StartsWith("USB\\", StringComparison.OrdinalIgnoreCase) && ultimo.Length >= 4 && ultimo.IndexOf('&') < 0)
                                return vid + "-" + ultimo;
                            uint padre;
                            if (CM_Get_Parent(out padre, nodo, 0) != 0) break;
                            nodo = padre;
                        }
                    }
                }
            }
            catch { }
            // Sin número de serie: el nombre (dos teléfonos con el mismo nombre compartirían carpeta)
            return "nombre-" + (nombre ?? "telefono");
        }

        // ---------------------------------------------------------------- registro de subcarpetas

        static string Registro(string raiz) { return Path.Combine(raiz, ".dispositivos.txt"); }

        static Dictionary<string, string> Leer(string raiz)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (File.Exists(Registro(raiz)))
                    foreach (var linea in File.ReadAllLines(Registro(raiz)))
                    {
                        int tab = linea.IndexOf('\t');
                        if (tab > 0) d[linea.Substring(0, tab)] = linea.Substring(tab + 1).Trim();
                    }
            }
            catch { }
            return d;
        }

        // Nombre de la subcarpeta del teléfono, o null si es la primera vez que se conecta con esta carpeta de destino
        public static string Carpeta(string raiz, string id)
        {
            string c;
            return Leer(raiz).TryGetValue(id, out c) && c.Length > 0 ? c : null;
        }

        public static void Guardar(string raiz, string id, string carpeta)
        {
            Directory.CreateDirectory(raiz);
            string f = Registro(raiz);
            bool nuevo = !File.Exists(f);
            if (!nuevo) File.SetAttributes(f, FileAttributes.Hidden);   // por si quedó de solo lectura
            File.AppendAllText(f, id + "\t" + carpeta + "\r\n");
            if (nuevo) File.SetAttributes(f, FileAttributes.Hidden);
        }

        static readonly Regex Mes = new Regex(@"^\d{4}-\d{2}$");

        // Propone un nombre de carpeta que no esté usado: "Apple iPhone", "Apple iPhone (2)"…
        public static string NombreLibre(string raiz, string nombre)
        {
            string limpio = Limpiar(nombre);
            if (limpio == null) limpio = L.T("Teléfono", "Phone");
            string intento = limpio;
            for (int n = 2; !Disponible(raiz, intento); n++) intento = limpio + " (" + n + ")";
            return intento;
        }

        // Saca los caracteres que no puede llevar una carpeta. null si no queda nada usable.
        public static string Limpiar(string nombre)
        {
            if (nombre == null) return null;
            var sb = new StringBuilder();
            foreach (char c in nombre.Trim()) sb.Append(Path.GetInvalidFileNameChars().Contains(c) ? ' ' : c);
            string s = Regex.Replace(sb.ToString(), @"\s+", " ").Trim().TrimEnd('.').Trim();
            if (s.Length == 0 || s.StartsWith(".") || Mes.IsMatch(s)) return null;
            return s.Length > 60 ? s.Substring(0, 60).Trim() : s;
        }

        // Que no sea la carpeta de otro teléfono ni una carpeta que ya exista
        public static bool Disponible(string raiz, string carpeta)
        {
            if (Leer(raiz).Values.Any(v => string.Equals(v, carpeta, StringComparison.OrdinalIgnoreCase))) return false;
            try { return !Directory.Exists(Path.Combine(raiz, carpeta)) && !File.Exists(Path.Combine(raiz, carpeta)); }
            catch { return false; }
        }

        // ---------------------------------------------------------------- fotos de antes de separar por teléfono

        // Lo que importaron versiones anteriores, directo en Destino\AAAA-MM\: las carpetas de mes y el registro
        public static List<string> CarpetasViejas(string raiz, out int archivos)
        {
            archivos = 0;
            var lista = new List<string>();
            try
            {
                if (!Directory.Exists(raiz)) return lista;
                var meses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string reg = Path.Combine(raiz, ".importados.txt");
                if (File.Exists(reg))
                    foreach (var linea in File.ReadAllLines(reg))
                    {
                        int barra = linea.IndexOf('/');
                        if (barra > 0) meses.Add(linea.Substring(0, barra));
                    }
                var deTelefonos = new HashSet<string>(Leer(raiz).Values, StringComparer.OrdinalIgnoreCase);
                foreach (var d in Directory.GetDirectories(raiz))
                {
                    string n = Path.GetFileName(d);
                    if (n.StartsWith(".") || deTelefonos.Contains(n)) continue;
                    if (!Mes.IsMatch(n) && !meses.Contains(n)) continue;
                    lista.Add(n);
                    archivos += Directory.GetFiles(d, "*", SearchOption.AllDirectories).Length;
                }
            }
            catch { }
            return lista;
        }

        // Mueve esas carpetas y el registro a la subcarpeta del teléfono (mismo disco: es instantáneo)
        public static void MoverViejas(string raiz, string carpeta, List<string> viejas)
        {
            string destino = Path.Combine(raiz, carpeta);
            Directory.CreateDirectory(destino);
            foreach (var n in viejas)
            {
                string desde = Path.Combine(raiz, n), hasta = Path.Combine(destino, n);
                if (Directory.Exists(hasta)) throw new IOException(L.T("ya existe ", "already exists: ") + hasta);
                Directory.Move(desde, hasta);
            }
            string reg = Path.Combine(raiz, ".importados.txt");
            if (File.Exists(reg)) File.Move(reg, Path.Combine(destino, ".importados.txt"));
        }

        // ---------------------------------------------------------------- ventana para elegir el nombre

        public static string PedirNombre(IWin32Window duenio, string raiz, Telefono tel, float s)
        {
            string propuesto = NombreLibre(raiz, tel.Nombre);
            Func<float, int> P = v => (int)Math.Round(v * s);
            using (var f = new Form())
            {
                f.Text = Ventana.NombreApp;
                f.Font = new Font("Segoe UI", 9.75f);
                f.AutoScaleMode = AutoScaleMode.None;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(P(460), P(190));
                var lbl = new Label
                {
                    Location = new Point(P(16), P(14)), Size = new Size(P(428), P(84)),
                    Text = L.T("Es la primera vez que conectas «", "This is the first time you connect “") + tel.Nombre +
                           L.T("». Sus fotos se van a guardar en una carpeta propia, para no mezclarlas con las de otros teléfonos.\n\nNombre de la carpeta:",
                               "”. Its photos will be saved in their own folder, so they don't get mixed with other phones' photos.\n\nFolder name:")
                };
                var txt = new TextBox { Location = new Point(P(16), P(102)), Width = P(428), Text = propuesto };
                var error = new Label { Location = new Point(P(16), P(130)), Size = new Size(P(300), P(40)), ForeColor = Color.FromArgb(190, 40, 30) };
                var ok = new Button { Text = "OK", Location = new Point(P(354), P(146)), Size = new Size(P(90), P(30)) };
                f.Controls.AddRange(new Control[] { lbl, txt, error, ok });
                f.AcceptButton = ok;
                string elegido = propuesto;
                ok.Click += (o, e) =>
                {
                    string limpio = Limpiar(txt.Text);
                    if (limpio == null) { error.Text = L.T("Escribe un nombre.", "Type a name."); return; }
                    if (!string.Equals(limpio, propuesto, StringComparison.OrdinalIgnoreCase) && !Disponible(raiz, limpio))
                    {
                        error.Text = L.T("Ya hay una carpeta con ese nombre.", "There's already a folder with that name.");
                        return;
                    }
                    elegido = limpio;
                    f.DialogResult = DialogResult.OK;
                };
                f.ShowDialog(duenio);   // si la cierran con la X, queda el nombre propuesto
                return elegido;
            }
        }
    }
}
