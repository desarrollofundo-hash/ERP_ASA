using System;

namespace CapaEntidad
{
    public class sper_repasistencia
    {
        public string asistencia { get; set; }
        public string punto_de_control { get; set; }
        public string tipo { get; set; }
        public DateTime fecha_hora_asistencia { get; set; }
        public string dni { get; set; }
        public string nombres { get; set; }
        public float año { get; set; }
        public float semana { get; set; }
        public string hoja { get; set; }
        public string estado { get; set; }
        public DateTime feccre { get; set; }
        public int usereg { get; set; }
        public string hostname { get; set; }
        public DateTime fecedit { get; set; }
        public int useedit { get; set; }

    }

    public class sper_subsidio
    {
        public string id { get; set; }
        public string empresa { get; set; }
        public string sede { get; set; }
        public string dni { get; set; }
        public string nombrecompleto { get; set; }
        public string area { get; set; }
        public string tipotrabajador { get; set; }
        public string tipodescanso { get; set; }
        public DateTime? feciniciosub { get; set; }
        public DateTime? fecfinsub { get; set; }
        public string mes { get; set; }
        public int año { get; set; }
        public int dias { get; set; }
        public DateTime? fechapresentacion { get; set; }
        public DateTime? fechaseguimiento { get; set; }
        public float montosubsidio { get; set; }
        public float montocontabilidad { get; set; }
        public string contingencia { get; set; }
        public string statusbienestar { get; set; }
        public string nittcitt { get; set; }
        public string obs { get; set; }
        public float añocarga { get; set; }
        public float semana { get; set; }
        public string hoja { get; set; }
        public string estado { get; set; }
        public DateTime feccre { get; set; }
        public int usereg { get; set; }
        public string hostname { get; set; }
        public DateTime fecedit { get; set; }
        public int useedit { get; set; }
    }

    public class SperMarcacionCampamento
    {
        public DateTime? FechaMarcacion { get; set; }     // date NULL
        public TimeSpan? HoraMarca { get; set; }          // time NULL
        public string TipoMarcacion { get; set; }         // varchar NULL
        public string Marcador { get; set; }              // varchar NULL
        public string Empresa { get; set; }               // varchar NULL
        public string Sede { get; set; }                  // varchar NULL
        public string CodCampamento { get; set; }         // varchar NULL
        public string Campamento { get; set; }            // varchar NULL
        public string CodCarpa { get; set; }              // varchar NULL
        public string Carpa { get; set; }                 // varchar NULL
        public string CodEspacio { get; set; }            // varchar NULL
        public string Espacio { get; set; }               // varchar NULL
        public string DNI { get; set; }                   // varchar NULL
        public string NombreCompleto { get; set; }        // varchar NULL
        public string EmpresaTrabajador { get; set; }     // varchar NULL
        public string Gerencia { get; set; }              // varchar NULL
        public string Area { get; set; }                  // varchar NULL
        public int? Ano { get; set; }                     // int NULL
        public int? Semana { get; set; }                  // int NULL
        public string Hoja { get; set; }                  // varchar NULL
        public string Estado { get; set; }                // varchar NULL
        public DateTime? FecCre { get; set; }             // datetime NULL
        public int? UseReg { get; set; }                  // int NULL
        public string Hostname { get; set; }              // varchar NULL
        public DateTime? FecEdit { get; set; }            // datetime NULL
        public int? UseEdit { get; set; }                 // int NULL
    }

    public class SperOcupabilidadCampamento
    {
        public int? Campamento { get; set; }                    // int NULL
        public string Nombre { get; set; }                      // varchar(180)
        public DateTime? FechaRegistro { get; set; }            // datetime NULL
        public string RazonSocial { get; set; }                 // varchar(180)
        public string Sede { get; set; }                        // varchar(180)
        public string Estad { get; set; }                       // varchar(20)
        public decimal? EspaciosDisponibles { get; set; }        // decimal(18,2) NULL
        public decimal? EspaciosOcupados { get; set; }           // decimal(18,2) NULL
        public decimal? EspaciosTotal { get; set; }              // decimal(18,2) NULL
        public decimal? Ocupabilidad { get; set; }               // decimal(18,2) NULL
        public int? Ano { get; set; }                            // int NULL
        public int? Semana { get; set; }                         // int NULL

        // Campos extra estándar
        public string Hoja { get; set; }                         // varchar(50) NULL
        public string Estado { get; set; }                       // varchar(20) NULL
        public DateTime? FecCre { get; set; }                    // datetime NULL
        public int? UseReg { get; set; }                         // int NULL
        public string Hostname { get; set; }                     // varchar(80) NULL
        public DateTime? FecEdit { get; set; }                   // datetime NULL
        public int? UseEdit { get; set; }                        // int NULL
    }


}
