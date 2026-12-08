using System;
using System.Runtime.InteropServices;

namespace ImportarIPhone
{
    // Pequeñas ayudas de Windows que no tienen que ver con el iPhone.
    public static class Sistema
    {
        // ------------------------------------------------------------ no suspender la PC

        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;

        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);

        // Mientras se copia, que la PC no se suspenda por inactividad (la pantalla sí puede apagarse).
        // Se llama desde el hilo de la ventana, que vive todo el tiempo que dura la app.
        public static void EvitarSuspension(bool evitar)
        {
            try { SetThreadExecutionState(evitar ? ES_CONTINUOUS | ES_SYSTEM_REQUIRED : ES_CONTINUOUS); } catch { }
        }

        // ------------------------------------------------------------ hacer parpadear el botón de la barra de tareas

        [StructLayout(LayoutKind.Sequential)]
        struct FLASHWINFO { public uint cbSize; public IntPtr hwnd; public uint dwFlags; public uint uCount; public uint dwTimeout; }

        [DllImport("user32.dll")]
        static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        const uint FLASHW_ALL = 3, FLASHW_TIMERNOFG = 12;

        // Parpadea hasta que el usuario vuelva a la ventana
        public static void Parpadear(IntPtr ventana)
        {
            try
            {
                var f = new FLASHWINFO { hwnd = ventana, dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG, uCount = uint.MaxValue };
                f.cbSize = (uint)Marshal.SizeOf(f);
                FlashWindowEx(ref f);
            }
            catch { }
        }
    }

    // Progreso en el botón de la app en la barra de tareas (la barrita verde detrás del ícono)
    public class ProgresoBarraTareas
    {
        public const int Nada = 0, Normal = 2, Error = 4, Pausa = 8;

        [ComImport, Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ITaskbarList3
        {
            // ITaskbarList
            void HrInit();
            void AddTab(IntPtr hwnd);
            void DeleteTab(IntPtr hwnd);
            void ActivateTab(IntPtr hwnd);
            void SetActiveAlt(IntPtr hwnd);
            // ITaskbarList2
            void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fFullscreen);
            // ITaskbarList3 (solo lo que usamos)
            void SetProgressValue(IntPtr hwnd, ulong ullCompleted, ulong ullTotal);
            void SetProgressState(IntPtr hwnd, int tbpFlags);
        }

        static readonly Guid CLSID_TaskbarList = new Guid("56FDF344-FD6D-11d0-958A-006097C9A090");

        readonly IntPtr ventana;
        ITaskbarList3 lista;

        public ProgresoBarraTareas(IntPtr ventana)
        {
            this.ventana = ventana;
            try
            {
                lista = (ITaskbarList3)Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_TaskbarList));
                lista.HrInit();
            }
            catch { lista = null; }
        }

        public void Valor(long hecho, long total)
        {
            if (lista == null) return;
            try { lista.SetProgressValue(ventana, (ulong)Math.Max(0, hecho), (ulong)Math.Max(1, total)); } catch { }
        }

        public void Estado(int estado)
        {
            if (lista == null) return;
            try { lista.SetProgressState(ventana, estado); } catch { }
        }
    }
}
