using System;
using System.Windows.Forms;

namespace ERPASA
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Frm_DestajoUva.Frm_ImpresionStiker());
            //Application.Run(new Frm_DestajoUva.Frm_ImpresionStikerPresentacion());
            //Application.Run(new Frm_DestajoUva.Frm_ImpresionPresentDest());
            //Application.Run(new Frm_Contabilidad.Frm_TablasMaestrasRendicion());
            //Application.Run(new Frm_Contabilidad.Frm_RepDetalle_RindeCuentas());
            //Application.Run(new Frm_Administracion.Frm_CargarTareoFinal());
            //Application.Run(new Frm_Contabilidad.Frm_RepMovilidad_RindeCuentas());
            //Application.Run(new Frm_Contabilidad.Frm_Rep_RindeCuentas());
            //Application.Run(new Frm_DestajoUva.Frm_RegistrarLecturaDestajo());
            //Application.Run(new Frm_DestajoUva.Frm_EnviarCuadreAExtech());
            //Application.Run(new Frm_DestajoUva.Frm_ProrrateoCajasPersona());
            //Application.Run(new Frm_DestajoUva.Frm_ReporteDestajo());
            Application.Run(new Frm_Login());
        }

    }

}
