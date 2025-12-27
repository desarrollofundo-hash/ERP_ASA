using System;

namespace CapaEntidad
{
    public class ce_liquidaciones
    {
        // Identificador
        public int? idliq { get; set; }  // Nullable para inserciones por TVP

        // Datos de embarque
        public string ShipmentCode { get; set; }

        // Datos del bloque
        public string growerblockid { get; set; }
        public string blockname { get; set; }

        // Información de transacción
        public decimal? trxtype { get; set; }
        public decimal? chargeorderby { get; set; }
        public string chargeid { get; set; }
        public string chargedescr { get; set; }
        public decimal? chargeratetype { get; set; }
        public decimal? invcqnt { get; set; }

        // Montos
        public decimal? saleamt { get; set; }
        public decimal? chgqnt { get; set; }
        public decimal? chgamt { get; set; }

        // Descripción del producto
        public string gwrproductdescr { get; set; }
        public string cmtyinvc { get; set; }
        public string vrtyinvc { get; set; }

        // Clasificación
        public decimal? styleorderby { get; set; }
        public string gradeinvc { get; set; }
        public decimal? gradeorderby { get; set; }
        public decimal? sizeorderby { get; set; }

        // Unidad y factores de cargo
        public string uom { get; set; }
        public string fcchargeidx { get; set; }
        public decimal? invcicqnt { get; set; }

        // Información de compañía
        public string astitle { get; set; }
        public string ascompanyname { get; set; }

        // Fechas de reporte
        public DateTime? reportdate { get; set; }
        public DateTime? date11 { get; set; }
        public DateTime? date12 { get; set; }

        // Datos del agricultor / productor
        public string growerid { get; set; }
        public string growername { get; set; }
        public DateTime? fecha { get; set; }

        // Datos del archivo origen
        public string Hoja { get; set; }
        public string NombreExcel { get; set; }
        public string Ruta { get; set; }

        // Estado y trazabilidad
        public string Estado { get; set; }
        public DateTime FecCre { get; set; }
        public int UseReg { get; set; }
        public string Hostname { get; set; }
        public DateTime? FecEdit { get; set; }
        public int? UseEdit { get; set; }
        public int? UseElim { get; set; }
    }

}
