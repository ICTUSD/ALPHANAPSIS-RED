using System;

namespace CLINICA.Conector.Interfaz
{
    public class Constante
    {
        public static string SinEdad = "28/02/1900";
        public char CC_NUL = Convert.ToChar(0);
        public char CC_SOH = Convert.ToChar(1);
        public char CC_STX = Convert.ToChar(2);
        public char CC_ETX = Convert.ToChar(3);
        public char CC_EOT = Convert.ToChar(4);
        public char CC_ENQ = Convert.ToChar(5);
        public char CC_ACK = Convert.ToChar(6);
        public char CC_BS = Convert.ToChar(8);
        public char CC_LF = Convert.ToChar(10);
        public char CC_NP = Convert.ToChar(12);
        public char CC_CR = Convert.ToChar(13);
        public char CC_SI = Convert.ToChar(15);
        public char CC_DLE = Convert.ToChar(16);
        public char CC_NAK = Convert.ToChar(21);
        public char CC_SYN = Convert.ToChar(22);
        public char CC_ETB = Convert.ToChar(23);
        public char CC_RS = Convert.ToChar(30);
        public char CC_BACKSLASH = Convert.ToChar(92);
        public char CC_SOMBRILLA = Convert.ToChar(94);
        public char CC_SB = Convert.ToChar(11);
        public char CC_EB = Convert.ToChar(28);
        public const int C_CodEmp = 1;
        public const int C_CodMonSoles = 1;
        public const int C_RegInactivos = 0;
        public const int C_RegActivos = 1;
        public const int C_RegTodos = 2;
        public const string C_IndAcc_G = "G";
        public const string C_IndAcc_A = "A";
        public const string C_IndAcc_V = "V";
        public const string C_IndAcc_I = "I";
        public const string C_Insert = "I";
        public const string C_Update = "U";
        public const string C_Delete = "D";
        public const string C_Activar = "A";
        public const string C_Desactivar = "T";
        public const int C_ModIng_D = 10001;
        public const int C_ModIng_E = 10002;
        public const int C_ModIng_C = 10003;
        public const int C_ModIng_S = 10004;
        public const int C_ModIng_I = 10005;
        public const int C_TipDat_E = 20001;
        public const int C_TipDat_D = 20002;
        public const int C_TipDat_A = 20003;
        public const int C_TipDat_F = 20004;
        public const int C_TipDat_I = 20005;
        public const int C_TipCom_P = 30001;
        public const int C_TipCom_V = 30002;
        public const int C_TipEst_S = 40001;
        public const int C_TipEst_C = 40002;
        public const int C_TipEst_X = 40003;
        public const int C_TipEst_N = 40004;
        public const int C_TipFor_R = 50001;
        public const int C_TipFor_M = 50002;
        public const int C_TipDoc_D = 60001;
        public const int C_TipDoc_P = 60002;
        public const int C_TipDoc_C = 60003;
        public const int C_TipDsc_P = 70001;
        public const int C_TipDsc_I = 70002;
        public const int C_TipAte_A = 80001;
        public const int C_TipAte_E = 80002;
        public const int C_TipAte_H = 80003;
        public const int C_EstEnt_L = 90001;
        public const int C_EstEnt_D = 90002;
        public const int C_EstEnt_C = 90003;
        public const int C_EstEnt_F = 90004;
        public const int C_TipEnt_D = 90005;
        public const int C_TipEnt_S = 90006;
        public const int C_EstRes_P = 100001;
        public const int C_EstRes_R = 100002;
        public const int C_EstRes_V = 100003;
        public const int C_EstRes_Z = 100004;
        public const int C_EstRes_C = 100005;
        public const int C_EstRes_A = 100006;
        public const int C_EstRes_I = 100007;
        public const int C_EstMue_P = 110001;
        public const int C_EstMue_C = 110002;
        public const int C_EstMue_N = 110003;
        public const int C_ForPag_A = 180001;
        public const int C_ForPag_R = 180002;
        public const int C_ForPag_C = 180003;
        public const int C_Espec_Lab = 1;
        public const int C_TipSer_A = 33;
        public const int C_TipSer_I = 34;
        public const int C_TipSer_S = 35;
        public const int C_TipMenI = 1;
        public const int C_TipMenE = 2;
        public const int C_TipMenC = 3;
        public const string C_TipCue_P = "P";
        public const string C_TipCue_C = "C";
        public const string C_Efac_X = "X";
        public const string C_Efac_N = "N";
        public const string C_Efac_P = "P";
        public const string C_Efac_T = "T";
        public const int C_TipDv_F = 120001;
        public const int C_TipDv_B = 120003;
        public const int C_TipCob_Efe = 130001;
        public const int C_OriRes_M = 140001;
        public const int C_OriRes_I = 140002;
        public const int C_OriRes_T = 140003;
        public const int C_IdEqui_MICRO60 = 150001;
        public const int C_IdEqui_PSM = 150002;
        public const int C_IdEqui_PENTRA60 = 150003;
        public const int C_IdEqui_COBASC111 = 150004;
        public const int C_IdEqui_SYSMEXKX21N = 150005;
        public const int C_IdEqui_ABL77 = 150006;
        public const int C_IdEqui_START = 150007;
        public const int C_IdEqui_VITROS250 = 150008;
        public const int C_IdEqui_AQT90 = 150009;
        public const int C_IdEqui_URISCANPROII = 150010;
        public const int C_IdEqui_METROLAB2300 = 150011;
        public const int C_IdEqui_MICRO60ES = 150012;
        public const int C_IdEqui_BT3000PLUS = 150013;
        public const int C_IdEqui_COBASE411 = 150014;
        public const int C_IdEqui_XL200 = 150015;
        public const int C_IdEqui_KONELAB60 = 150016;
        public const int C_IdEqui_COBASC311 = 150017;
        public const int C_IdEqui_ELECSYS2010 = 150018;
        public const int C_IdEqui_MINIVIDAS = 150019;
        public const int C_IdEqui_MS95H = 150020;
        public const int C_IdEqui_SYSMEXXS1000i = 150021;
        public const int C_IdEqui_COMBISCAN500 = 150022;
        public const int C_IdEqui_BS200 = 150023;
        public const int C_IdEqui_BC3000plus = 150024;
        public const int C_IdEqui_BC5380 = 150025;
        public const int C_IdEqui_SYSMEXXT1800i = 150026;
        public const int C_IdEqui_MISSIONEXPERTU500 = 150027;
        public const int C_IdEqui_PATHFAST = 150028;
        public const int C_IdEqui_SELECTRA = 150029;
        public const int C_IdEqui_CB400i = 150030;
        public const int C_IdEqui_BC5800 = 150031;
        public const int C_IdEqui_URISED = 150032;
        public const int C_IdEqui_MAGLUMI2000 = 150033;
        public const int C_IdEqui_RT7600 = 150034;
        public const int C_IdEqui_ARCHITECTC8000 = 150035;
        public const int C_IdEqui_CHEMRAY120 = 150036;
        public const int C_IdEqui_MYTHIC18 = 150037;
        public const int C_IdEqui_COAGULRT2204 = 150038;
        public const int C_IdEqui_URIT8260 = 150039;
        public const int C_IdEqui_AIA900 = 150040;
        public const int C_IdEqui_Hb9210 = 150041;
        public const string C_TipUsuWeb_U = "U";
        public const string C_TipUsuWeb_P = "P";
        public const string C_TipUsuWeb_M = "M";
        public const string C_TipUsuWeb_E = "E";
        public const string C_PerAte = "PerAte";
        public const string C_PerCta = "PerCta";
        public const string C_PerTec = "PerTec";
        public const string C_PerMDI = "PerMDI";
        public const string C_PerMed = "PerMed";
        public const string C_PerARP = "PerARP";
        public const string C_PerCIC = "PerCIC";
        public const string C_PerAdm = "PerAdm";
        public const string C_PerTMu = "PerTMu";
        public const string C_MenPer = "No tiene permiso para realizar esta acción.";
        public const string C_TitPer = "Error";
        public const string C_MarSupDefault = "1.0";
        public const string C_MarIzqDefault = "1.0";
        public const string C_MarDerDefault = "1.0";
        public const string C_MarInfDefault = "1.0";
        public const int C_FacImpMar = 540;
        public const int C_FacImpCam = 570;
        public const double C_FacCon_mm_to_en = 56.692913386;
        public const double C_FacCon_cm_to_en = 566.92913386;
        public const int C_TipAgr_Predet = 1;
        public const int C_TipAgr_AreaYPredet = 2;
        public const int C_TipAgr_MuestraYPredet = 3;
        public const int C_TipAgr_AreaYMuestraYPredet = 4;
        public const int C_TipAgr_MuestraYAreaYPredet = 5;
        public const int C_CodSIm_Servicio = 1;
        public const int C_CodSIm_Secuencia = 2;
        public const int C_CodSIm_AreaYServ = 3;
        public const int C_CodSIm_AreaYSecu = 4;
        public const int C_CodSIm_EstrYServ = 5;
        public const int C_CodSIm_EstrYSecu = 6;
        public const int C_CodSIm_AreaEstrYServ = 7;
        public const int C_CodSIm_AreaEstrYSecu = 8;
        public const int C_CodSIA_IdAten = 1;
        public const int C_CodSIA_NomPac = 2;
        public const string C_ClaveSIGLA = "SOFTWARE\\SIGLA";
        public const string C_ClaveINTERFACES = "SOFTWARE\\SIGLA\\INTERFACES";
        public const string C_ClaveSISEXTATEN = "SOFTWARE\\SIGLA\\INTERFACES\\SISEXTATEN";
        public const string C_ClientePredeterminado = "SOFTWARE\\SIGLA\\ACCIONES\\AL INGRESAR ORDEN";
        public const int C_MODING_HC_DI = 27001;
        public const int C_MODING_HC_ES = 27002;
        public const int C_MODING_HC_EM = 27003;
        public const int C_MODING_HC_EB = 27004;
        public const int C_MODING_HC_DM = 27005;
        public const int C_MODING_HC_TP = 27010;
        public const int C_MODING_HC_ST = 27011;
        public const int C_MODING_HC_S2 = 27012;
        public const int C_EstCivil_S = 210001;
        public const int C_EstCivil_C = 210002;
        public const int C_EstCivil_D = 210003;
        public const int C_EstCivil_V = 210004;
        public const int C_EstCivil_CON = 210005;
        public const int C_ConPac_Apto = 1;
        public const int C_ConPac_AptoRestriccion = 2;
        public const int C_ConPac_NoApto = 3;
        public const int C_ConPac_Observado = 4;
        public const int C_ConPac_SoloEvaluado = 5;
        public const int C_TC_CheckBox = 1;
        public const int C_TC_Label = 2;
        public const int C_Color_Control = 1;
        public const int C_Color_Blanco = 2;
        public const int C_Color_Amarillo = 3;
        public const string C_Opc_Si = "S";
        public const string C_Opc_No = "N";
        public const string C_Opc_AVeces = "A";
        public const string C_Opc_ODerecho = "D";
        public const string C_Opc_OIzquierdo = "I";
        public const string C_Opc_Ambos = "A";
        public const string C_Opc_Ninguno = "N";
        public const string C_Opc_Constante = "C";
        public const string C_Opc_DeVezEnCuando = "D";
        public const string C_Opc_Nunca = "N";
        public const string C_Opc_Directa = "D";
        public const string C_Opc_Indirecta = "I";
        public const string C_TipBro_A = "A";
        public const string C_TipBro_B = "B";
        public const string C_TipBro_C = "C";
        public const string C_TipBro_0 = "0";
        public const string C_TipCan_E = "E";
        public const string C_TipCan_C = "C";
        public const string C_TipCan_0 = "0";
        public const string C_CuaCan_A = "A";
        public const string C_CuaCan_B = "B";
        public const string C_CuaCan_C = "C";
        public const string C_CuaCan_0 = "0";
        public const int C_IndObs_NoDefinido = 0;
        public const int C_IndObs_NoObservado = 1;
        public const int C_IndObs_Observado = 2;
        public const int C_IndObs_Levantado = 3;
        public const int C_TipMen_I = 1;
        public const int C_TipMen_E = 2;
        public const int C_TipMen_C = 3;
        public const int C_TCh_Egreso = 2;
        public const int C_TCh_Preocupacional = 1;
        public const int C_TCl_Neonatal = 8;
        public const int C_NivDet_Cabecera = 0;
        public const int C_NivDet_Detalle = 1;
        public const int C_LogUsa_Control = 1;
        public const int C_LogUsa_Sede = 2;
        private int mCodCon;
        private int mCodTCo;
        private int mId;
        private string mDesCon;
        private string mAbrevi;
        private string mAudCre;
        private string mAudMod;
        private string mDesTco;
        private string mNombre;
        private string mIndEli;
        private bool mIndSis;
        private bool mIndReg;
        private bool mIndModificacion;
        private int? mSigApl;

        public Constante()
        {
            this.mCodCon = 0;
            this.mCodTCo = 0;
            this.mId = 0;
            this.mDesCon = "";
            this.mAbrevi = "";
            this.mAudCre = "";
            this.mAudMod = "";
            this.mDesTco = "";
            this.mNombre = "";
            this.mIndSis = false;
            this.mIndReg = false;
            this.mSigApl = new int?();
            this.mIndModificacion = false;
        }

        public int CodCon
        {
            get
            {
                return this.mCodCon;
            }
            set
            {
                this.mCodCon = value;
            }
        }

        public int CodTCo
        {
            get
            {
                return this.mCodTCo;
            }
            set
            {
                this.mCodTCo = value;
            }
        }

        public string DesCon
        {
            get
            {
                return this.mDesCon;
            }
            set
            {
                this.mDesCon = value;
            }
        }

        public string Abrevi
        {
            get
            {
                return this.mAbrevi;
            }
            set
            {
                this.mAbrevi = value;
            }
        }

        public bool IndSis
        {
            get
            {
                return this.mIndSis;
            }
            set
            {
                this.mIndSis = value;
            }
        }

        public bool IndReg
        {
            get
            {
                return this.mIndReg;
            }
            set
            {
                this.mIndReg = value;
            }
        }

        public string AudCre
        {
            get
            {
                return this.mAudCre;
            }
            set
            {
                this.mAudCre = value;
            }
        }

        public string AudMod
        {
            get
            {
                return this.mAudMod;
            }
            set
            {
                this.mAudMod = value;
            }
        }

        public int Id
        {
            get
            {
                return this.mId;
            }
            set
            {
                this.mId = value;
            }
        }

        public string Nombre
        {
            get
            {
                return this.mNombre;
            }
            set
            {
                this.mNombre = value;
            }
        }

        public string DesTCo
        {
            get
            {
                return this.mDesTco;
            }
            set
            {
                this.mDesTco = value;
            }
        }

        public string IndEli
        {
            get
            {
                return this.mIndEli;
            }
            set
            {
                this.mIndEli = value;
            }
        }

        public int? SigApl
        {
            get
            {
                return this.mSigApl;
            }
            set
            {
                this.mSigApl = value;
            }
        }

        public bool IndModificacion
        {
            get
            {
                return this.mIndModificacion;
            }
            set
            {
                this.mIndModificacion = value;
            }
        }

        public enum TipoObjeto
        {
            DataTable = 1,
            Form = 2,
            ReportClass = 3,
            ReportDocument = 4,
        }

        public enum SistemasExternos
        {
            Ninguno,
            Estandar,
            Oncosalud,
            PUCP,
            ClinJesusNorte,
            Biosmed,
            INPPARES,
            InterfazVITROS,
            LolCli,
            ClinAnaStahl,
            CardioClinic,
            PolSanGabriel,
            HospJoseATello,
            HospSanJuanLurig,
            HospHonorioDelgado,
            CliBelen,
            HospVictorLazarte,
        }

        public enum Permisos
        {
            ConsultarSede = 100,
            CrearSede = 101,
            ModificarSede = 102,
            ActivarSede = 103,
            DesactivarSede = 104,
            EliminarSede = 105,
            ImprimirSede = 106,
            OcultarCamposSede = 107,
            MostrarCamposSede = 108,
            ConsultarEspecialidad = 109,
            CrearEspecialidad = 110,
            ModificarEspecialidad = 111,
            ActivarEspecialidad = 112,
            DesactivarEspecialidad = 113,
            EliminarEspecialidad = 114,
            ImprimirEspecialidad = 115,
            OcultarCamposEspecialidad = 116,
            MostrarCamposEspecialidad = 117,
            ConsultarAreaTrabajo = 118,
            CrearAreaTrabajo = 119,
            ModificarAreaTrabajo = 120,
            ActivarAreaTrabajo = 121,
            DesactivarAreaTrabajo = 122,
            EliminarAreaTrabajo = 123,
            ImprimirAreaTrabajo = 124,
            OcultarCamposAreaTrabajo = 125,
            MostrarCamposAreaTrabajo = 126,
            ConsultarMetodo = 127,
            CrearMetodo = 128,
            ModificarMetodo = 129,
            ActivarMetodo = 130,
            DesactivarMetodo = 131,
            EliminarMetodo = 132,
            ImprimirMetodo = 133,
            OcultarCamposMetodo = 134,
            MostrarCamposMetodo = 135,
            ConsultarMuestra = 136,
            CrearMuestra = 137,
            ModificarMuestra = 138,
            ActivarMuestra = 139,
            DesactivarMuestra = 140,
            EliminarMuestra = 141,
            ImprimirMuestra = 142,
            OcultarCamposMuestra = 143,
            MostrarCamposMuestra = 144,
            ConsultarComponente = 145,
            CrearComponente = 146,
            ModificarComponente = 147,
            ActivarComponente = 148,
            DesactivarComponente = 149,
            EliminarComponente = 150,
            ImprimirComponente = 151,
            OcultarCamposComponente = 152,
            MostrarCamposComponente = 153,
            ConsultarTipoServicio = 154,
            CrearTipoServicio = 155,
            ModificarTipoServicio = 156,
            ActivarTipoServicio = 157,
            DesactivarTipoServicio = 158,
            EliminarTipoServicio = 159,
            ImprimirTipoServicio = 160,
            OcultarCamposTipoServicio = 161,
            MostrarCamposTipoServicio = 162,
            ConsultarServicio = 163,
            CrearServicio = 164,
            ModificarServicio = 165,
            ActivarServicio = 166,
            DesactivarServicio = 167,
            EliminarServicio = 168,
            ImprimirServicio = 169,
            OcultarCamposServicio = 170,
            MostrarCamposServicio = 171,
            ConsultarCIE10 = 172,
            CrearCIE10 = 173,
            ModificarCIE10 = 174,
            ActivarCIE10 = 175,
            DesactivarCIE10 = 176,
            EliminarCIE10 = 177,
            ImprimirCIE10 = 178,
            OcultarCamposCIE10 = 179,
            MostrarCamposCIE10 = 180,
            ConsultarTipoCliente = 181,
            CrearTipoCliente = 182,
            ModificarTipoCliente = 183,
            ActivarTipoCliente = 184,
            DesactivarTipoCliente = 185,
            EliminarTipoCliente = 186,
            ImprimirTipoCliente = 187,
            OcultarCamposTipoCliente = 188,
            MostrarCamposTipoCliente = 189,
            ConsultarCliente = 190,
            CrearCliente = 191,
            ModificarCliente = 192,
            ActivarCliente = 193,
            DesactivarCliente = 194,
            EliminarCliente = 195,
            ImprimirCliente = 196,
            OcultarCamposCliente = 197,
            MostrarCamposCliente = 198,
            ConsultarPersona = 199,
            CrearPersona = 200,
            ModificarPersona = 201,
            ActivarPersona = 202,
            DesactivarPersona = 203,
            EliminarPersona = 204,
            ImprimirPersona = 205,
            OcultarCamposPersona = 206,
            MostrarCamposPersona = 207,
            ConsultarTarifaEspecial = 208,
            CrearTarifaEspecial = 209,
            ModificarTarifaEspecial = 210,
            ActivarTarifaEspecial = 211,
            DesactivarTarifaEspecial = 212,
            EliminarTarifaEspecial = 213,
            ImprimirTarifaEspecial = 214,
            OcultarCamposTarifaEspecial = 215,
            MostrarCamposTarifaEspecial = 216,
            ConsultarUnidad = 217,
            CrearUnidad = 218,
            ModificarUnidad = 219,
            ActivarUnidad = 220,
            DesactivarUnidad = 221,
            EliminarUnidad = 222,
            ImprimirUnidad = 223,
            OcultarCamposUnidad = 224,
            MostrarCamposUnidad = 225,
            ConsultarTipoChequeo = 226,
            CrearTipoChequeo = 227,
            ModificarTipoChequeo = 228,
            ActivarTipoChequeo = 229,
            DesactivarTipoChequeo = 230,
            EliminarTipoChequeo = 231,
            ImprimirTipoChequeo = 232,
            OcultarCamposTipoChequeo = 233,
            MostrarCamposTipoChequeo = 234,
            ConsultarPuestoTrabajo = 235,
            CrearPuestoTrabajo = 236,
            ModificarPuestoTrabajo = 237,
            ActivarPuestoTrabajo = 238,
            DesactivarPuestoTrabajo = 239,
            EliminarPuestoTrabajo = 240,
            ImprimirPuestoTrabajo = 241,
            OcultarCamposPuestoTrabajo = 242,
            MostrarCamposPuestoTrabajo = 243,
            ConsultarEquipoAutomatizado = 244,
            CrearEquipoAutomatizado = 245,
            ModificarEquipoAutomatizado = 246,
            ActivarEquipoAutomatizado = 247,
            DesactivarEquipoAutomatizado = 248,
            EliminarEquipoAutomatizado = 249,
            ImprimirEquipoAutomatizado = 250,
            OcultarCamposEquipoAutomatizado = 251,
            MostrarCamposEquipoAutomatizado = 252,
            ConsultarPlanoHematologico = 253,
            CrearPlanoHematologico = 254,
            ConsultarTipoInsumo = 255,
            CrearTipoInsumo = 256,
            ModificarTipoInsumo = 257,
            ActivarTipoInsumo = 258,
            DesactivarTipoInsumo = 259,
            EliminarTipoInsumo = 260,
            ImprimirTipoInsumo = 261,
            OcultarCamposTipoInsumo = 262,
            MostrarCamposTipoInsumo = 263,
            ConsultarSubtipoInsumo = 264,
            CrearSubtipoInsumo = 265,
            ModificarSubtipoInsumo = 266,
            ActivarSubtipoInsumo = 267,
            DesactivarSubtipoInsumo = 268,
            EliminarSubtipoInsumo = 269,
            ImprimirSubtipoInsumo = 270,
            OcultarCamposSubtipoInsumo = 271,
            MostrarCamposSubtipoInsumo = 272,
            ConsultarInsumo = 273,
            CrearInsumo = 274,
            ModificarInsumo = 275,
            ActivarInsumo = 276,
            DesactivarInsumo = 277,
            EliminarInsumo = 278,
            ImprimirInsumo = 279,
            OcultarCamposInsumo = 280,
            MostrarCamposInsumo = 281,
            ConsultarProveedor = 282,
            CrearProveedor = 283,
            ModificarProveedor = 284,
            ActivarProveedor = 285,
            DesactivarProveedor = 286,
            EliminarProveedor = 287,
            ImprimirProveedor = 288,
            OcultarCamposProveedor = 289,
            MostrarCamposProveedor = 290,
            ConsultarTipoMovimiento = 291,
            CrearTipoMovimiento = 292,
            ModificarTipoMovimiento = 293,
            ActivarTipoMovimiento = 294,
            DesactivarTipoMovimiento = 295,
            EliminarTipoMovimiento = 296,
            ImprimirTipoMovimiento = 297,
            OcultarCamposTipoMovimiento = 298,
            MostrarCamposTipoMovimiento = 299,
            ConsultarAlmacen = 300,
            CrearAlmacen = 301,
            ModificarAlmacen = 302,
            ActivarAlmacen = 303,
            DesactivarAlmacen = 304,
            EliminarAlmacen = 305,
            ImprimirAlmacen = 306,
            OcultarCamposAlmacen = 307,
            MostrarCamposAlmacen = 308,
            ConsultarConstante = 309,
            CrearConstante = 310,
            ModificarConstante = 311,
            ActivarConstante = 312,
            DesactivarConstante = 313,
            EliminarConstante = 314,
            ImprimirConstante = 315,
            OcultarCamposConstante = 316,
            MostrarCamposConstante = 317,
            ConsultarMoneda = 318,
            CrearMoneda = 319,
            ModificarMoneda = 320,
            ActivarMoneda = 321,
            DesactivarMoneda = 322,
            EliminarMoneda = 323,
            ImprimirMoneda = 324,
            OcultarCamposMoneda = 325,
            MostrarCamposMoneda = 326,
            GrabarTipoCambio = 327,
            ConsultarUsuario = 328,
            CrearUsuario = 329,
            ModificarUsuario = 330,
            ActivarUsuario = 331,
            DesactivarUsuario = 332,
            EliminarUsuario = 333,
            ImprimirUsuario = 334,
            OcultarCamposUsuario = 335,
            MostrarCamposUsuario = 336,
            ConsultarControl = 337,
            ConsultarTipoConstante = 338,
            CrearTipoConstante = 339,
            ModificarTipoConstante = 340,
            ActivarTipoConstante = 341,
            DesactivarTipoConstante = 342,
            EliminarTipoConstante = 343,
            ImprimirTipoConstante = 344,
            OcultarCamposTipoConstante = 345,
            MostrarCamposTipoConstante = 346,
            ConsultarPerfil = 347,
            CrearPerfil = 348,
            ModificarPerfil = 349,
            ActivarPerfil = 350,
            DesactivarPerfil = 351,
            EliminarPerfil = 352,
            ImprimirPerfil = 353,
            OcultarCamposPerfil = 354,
            MostrarCamposPerfil = 355,
            ConsultarTipoCambio = 356,
            ConsultarConfigurarPianoHemato = 358,
            GrabarConfigurarPianoHemato = 359,
            DefinicionSistemaAcceso = 360,
            AtencionPacienteAcceso = 361,
            FacturacionCobranzasAcceso = 362,
            InventarioInsumosAcceso = 363,
            ControlCalidadAnaliticaAcceso = 364,
            ConsultarAtencionesRegistradas = 365,
            CrearOrden = 366,
            CrearOrdenInvestigacionClinica = 367,
            CrearOrdenSaludOcupacional = 368,
            ModificarOrden = 369,
            ModificarOrdenInvestigacionClinica = 370,
            ModificarOrdenSaludOcupacional = 371,
            EjecutarOrdenesDesdeArchivo = 372,
            ActivarOrden = 373,
            ActivarOrdenInvestigacionClinica = 374,
            ActivarOrdenSaludOcupacional = 375,
            DesactivarOrden = 376,
            DesactivarOrdenInvestigacionClinica = 377,
            DesactivarOrdenSaludOcupacional = 378,
            EliminarOrden = 379,
            EliminarOrdenInvestigacionClinica = 380,
            EliminarOrdenSaludOcupacional = 381,
            ImprimirAtencionesRegistradasLista = 382,
            ImprimirAtencionesRegistradasOrden = 383,
            ImprimirAtencionesRegistradasResultado = 384,
            ImprimirAtencionesRegistradasHistorialGrafico = 385,
            ImprimirAtencionesRegistradasHistorialColumnado = 386,
            ImprimirAtencionesRegistradasEtiquetaCodigoBarra = 387,
            ImprimirAtencionesRegistradasEtiquetaSobrePacientes = 388,
            ImprimirAtencionesRegistradasEtiquetaCredencialesWeb = 389,
            ImprimirAtencionesRegistradasHistoriaClinicaAtencion = 390,
            OcultarCamposOrden = 391,
            MostrarCamposOrden = 392,
            EjecutarResultados = 393,
            EjecutarEntregaResultados = 394,
            EjecutarDescargaMasivaResultados = 395,
            EjecutarTomaMuestra = 396,
            EjecutarRecoleccionVerificacionMuestra = 397,
            EjecutarInformeMedico = 398,
            EjecutarAtencionesRegistradasVinculosServicios = 399,
            EjecutarAtencionesRegistradasVinculosMuestras = 400,
            EjecutarAtencionesRegistradasVinculosFacturacion = 401,
            ConsultarServiciosRegistrados = 402,
            ModificarServiciosRegistrados = 403,
            ImprimirServiciosRegistrados = 404,
            OcultarCamposServiciosRegistrados = 405,
            MostrarCamposServiciosRegistrados = 406,
            ConsultarMuestrasNoRecolectadas = 407,
            EjecutarCapturarMuestras = 408,
            EjecutarTomaMuestras = 409,
            ImprimirMuestrasNoRecolectadasLista = 410,
            ImprimirMuestrasNoRecolectadasOrdenAtencion = 411,
            ImprimirMuestrasNoRecolectadasEtiquetasCodigoBarra = 412,
            EjecutarMuestrasNoRecolectadasVinculosMuestras = 413,
            OcultarCamposMuestrasNoRecolectadas = 414,
            MostrarCamposMuestrasNoRecolectadas = 415,
            ConsultarMuestrasNoVerificadas = 416,
            EjecutarCapturarVerificacion = 417,
            ImprimirMuestrasNoVerificadas = 418,
            OcultarCamposMuestrasNoVerificadas = 419,
            MostrarCamposMuestrasNoVerificadas = 420,
            EjecutarMuestrasNoVerificadasVinculosMuestras = 421,
            ConsultarDerivacionMuestras = 422,
            CrearDerivacionMuestras = 423,
            ModificarDerivacionMuestras = 424,
            ActivarDerivacionMuestras = 425,
            DesactivarDerivacionMuestras = 426,
            EliminarDerivacionMuestras = 427,
            EjecutarDerivacionMuestrasConfirmarEntrega = 428,
            ImprimirDerivacionMuestrasListaCargos = 429,
            ImprimirDerivacionMuestrasCargo = 430,
            OcultarCamposDerivacionMuestras = 431,
            MostrarCamposDerivacionMuestras = 432,
            ConsultarResultadosNoIngresados = 433,
            CrearResultadosNoIngresados = 434,
            ImprimirResultadosNoIngresadosLista = 435,
            ImprimirResultadosNoIngresadosHojaTrabajoLista = 436,
            ImprimirResultadosNoIngresadosHojaTrabajoPlanilla = 437,
            EjecutarResultadosNoIngresadosVinculosServicios = 438,
            EjecutarResultadosNoIngresadosVinculosMuestras = 439,
            OcultarCamposResultadosNoIngresados = 440,
            MostrarCamposResultadosNoIngresados = 441,
            ConsultarResultadosNoConforme = 442,
            CrearResultadosNoConforme = 443,
            ImprimirResultadosNoConforme = 444,
            EjecutarResultadosNoConformeVinculosServicios = 445,
            EjecutarResultadosNoConformeVinculosComentarios = 446,
            OcultarCamposResultadosNoConforme = 447,
            MostrarCamposResultadosNoConforme = 448,
            ConsultarResultadosNoValidados = 449,
            AprobarResultadosNoValidados = 450,
            ImprimirResultadosNoValidados = 451,
            EjecutarResultadosNoValidadosVinculosServicios = 452,
            OcultarCamposResultadosNoValidados = 453,
            MostrarCamposResultadosNoValidados = 454,
            ConsultarResultadosProntaEntrega = 455,
            CrearResultadosProntaEntrega = 456,
            ImprimirResultadosProntaEntrega = 457,
            EjecutarResultadosProntaEntregaVinculosServicios = 458,
            OcultarCamposResultadosProntaEntrega = 459,
            MostrarCamposResultadosProntaEntrega = 460,
            ConsultarResultadosNoImpresos = 461,
            CrearResultadosNoImpresos = 462,
            ImprimirResultadosNoImpresos = 463,
            EjecutarResultadosNoImpresosVinculosServicios = 464,
            OcultarCamposResultadosNoImpresos = 465,
            MostrarCamposResultadosNoImpresos = 466,
            ConsultarResultadosNoEntregados = 467,
            CrearResultadosNoEntregados = 468,
            ImprimirResultadosNoEntregadosLista = 469,
            ImprimirResultadosNoEntregadosResultado = 470,
            EjecutarResultadosNoEntregadosCorreo = 471,
            EjecutarResultadosNoEntregadosVinculosServicios = 472,
            OcultarCamposResultadosNoEntregados = 473,
            MostrarCamposResultadosNoEntregados = 474,
            ConsultarInformesNoIngresados = 475,
            CrearInformesNoIngresados = 476,
            ImprimirInformesNoIngresados = 477,
            EjecutarInformesNoIngresadosVinculosServicios = 478,
            OcultarCamposInformesNoIngresados = 479,
            MostrarCamposInformesNoIngresados = 480,
            ConsultarInformesNoAprobados = 481,
            AprobarInformesNoAprobados = 482,
            ImprimirInformesNoAprobados = 483,
            EjecutarInformesNoAprobadosVinculosServicios = 484,
            OcultarCamposInformesNoAprobados = 485,
            MostrarCamposInformesNoAprobados = 486,
            ConsultarEvaluacionesNoRealizadas = 487,
            ImprimirEvaluacionesNoRealizadas = 488,
            EjecutarEvaluacionesNoRealizadasVinculosFichasMedicas = 489,
            OcultarCamposEvaluacionesNoRealizadas = 490,
            MostrarCamposEvaluacionesNoRealizadas = 491,
            ConsultarEvaluacionesNoAuditadas = 492,
            ImprimirEvaluacionesNoAuditadasLista = 493,
            EjecutarEvaluacionesNoAuditadasVinculosFichasMedicas = 494,
            EjecutarEvaluacionesNoAuditadasInforme = 495,
            OcultarCamposEvaluacionesNoAuditadas = 496,
            MostrarCamposEvaluacionesNoAuditadas = 497,
            ConsultarProduccionAtenciones = 498,
            EjecutarProduccionAtencionesDetPacs = 499,
            EjecutarProduccionAtencionesDetPacsServs = 500,
            EjecutarProduccionAtencionesImpEntDetPacs = 501,
            EjecutarProduccionAtencionesImpEntDetPacsServs = 502,
            EjecutarProduccionAtencionesRecConDetPacs = 503,
            EjecutarProduccionAtencionesRecConDetPacsServs = 504,
            EjecutarProduccionAtencionesFacCobDetPacs = 505,
            EjecutarProduccionServiciosDetPacsXServ = 506,
            EjecutarProduccionServiciosDetPacsXArea = 507,
            EjecutarMovimientoCajaDiaria = 508,
            EjecutarCuadroDetalleAnalisisImpresosPacsServs = 509,
            EjecutarCuadroDetalleAnalisisPatologicosPacsServs = 510,
            EjecutarCuadroDetalleResultadosPatologicosPacsServs = 511,
            EjecutarCuadroDetalleResultadosPacsServs = 512,
            EjecutarCuadroResumenSolicitudesServsVSTiposAt = 513,
            EjecutarCuadroResumenSolicitudesAreaVSTiposAT = 514,
            EjecutarListaResultadosProcesados = 515,
            EjecutarCuadroResumenSolicitudesServsVSSedes = 516,
            EjecutarCuadroResumenSolicitudesServsVSDias = 517,
            EjecutarCuadroResumenSolicitudesClientVSTipoCli = 518,
            EjecutarCuadroResumenSolicitudesClientVSMes = 519,
            EjecutarProduccionAtencionesDetServs = 520,
            EjecutarIndicadoresEntregaSegunImpresion = 521,
            EjecutarListaResultadosModificados = 522,
            EjecutarCuadroResumenSemoOMenTipoCliYClients = 523,
            ConsultarEstadisticasControl = 524,
            EjecutarRendimientoPorHorasTranscurridas = 525,
            EjecutarServiciosRealizadosPorSemestre = 526,
            EjecutarResultadosObtenidosPorSemestre = 527,
            EjecutarResultadosObtenidosPorMes = 528,
            EjecutarResultadosObtenidosPruebaServicio = 529,
            EjecutarInformeResultadoPrueba = 530,
            EjecutarResultadoPruebaCondicionadaPorOtra = 531,
            EjecutarResistenciaAntibiotica = 532,
            ConsultarFacturacion = 533,
            EjecutarFacturacionGenerar = 534,
            CrearFacturacion = 535,
            ModificarFacturacion = 536,
            DesactivarFacturacion = 537,
            RemunerarFacturacion = 538,
            CobranzaFacturacion = 539,
            ImprimirFacturacionLista = 540,
            ImprimirFacturacionDocumentoVenta = 541,
            ImprimirFacturacionLoteDocumentosVenta = 542,
            EjecutarFacturacionVinculosOrdenes = 543,
            EjecutarFacturacionVinculosCobranzas = 544,
            EjecutarFacturacionVinculosExportarVentas = 545,
            OcultarCamposFacturacion = 546,
            MostrarCamposFacturacion = 547,
            ConsultarOrdenesNoFacturadas = 548,
            GenerarOrdenesNoFacturadas = 549,
            ImprimirOrdenesNoFacturadasLista = 550,
            EjecutarOrdenesNoFacturadasVinculosServicios = 551,
            OcultarCamposOrdenesNoFacturadas = 552,
            MostrarCamposOrdenesNoFacturadas = 553,
            ConsultarFacturacionNoCancelada = 554,
            RemunerarFacturacionNoCancelada = 555,
            CobranzaFacturacionNoCancelada = 556,
            ImprimirFacturacionNoCanceladaLista = 557,
            EjecutarFacturacionNoCanceladaVinculosOrdenes = 558,
            OcultarCamposFacturacionNoCancelada = 559,
            MostrarCamposFacturacionNoCancelada = 560,
            ConsultarFacturacionVencida = 561,
            RemunerarFacturacionVencida = 562,
            CobranzaFacturacionVencida = 563,
            ImprimirFacturacionVencidaLista = 564,
            EjecutarFacturacionVencidaVinculosOrdenes = 565,
            OcultarCamposFacturacionVencida = 566,
            MostrarCamposFacturacionVencida = 567,
            ConsultarMovimientoInsumo = 568,
            CrearMovimientoInsumo = 569,
            ModificarMovimientoInsumo = 570,
            ActivarMovimientoInsumo = 571,
            DesactivarMovimientoInsumo = 572,
            EliminarMovimientoInsumo = 573,
            ImprimirMovimientoInsumo = 574,
            OcultarCamposMovimientoInsumo = 575,
            MostrarCamposMovimientoInsumo = 576,
            ConsultarMovimientoStock = 577,
            EjecutarStockActualInsumos = 578,
            EjecutarMovimientoInsumos = 579,
            EjecutarConsumoInsumoRealVSAten = 580,
            EjecutarControlStockSegunVencimiento = 581,
            ConsultarPruebasDefinidas = 582,
            CrearPruebasDefinidas = 583,
            ModificarPruebasDefinidas = 584,
            ActivarPruebasDefinidas = 585,
            DesactivarPruebasDefinidas = 586,
            EliminarPruebasDefinidas = 587,
            ImprimirPruebasDefinidas = 588,
            EjecutarPruebasDefinidasVinculosNivelesControl = 589,
            OcultarCamposPruebasDefinidas = 590,
            MostrarCamposPruebasDefinidas = 591,
            ConsultarControlesRealizados = 592,
            GrabarControlesRealizados = 593,
            ImprimirControlesRealizados = 594,
            ImprimirMuestrasNoRecolectadas = 595,
            ConsultarInformesNoCerrados = 596,
            ImprimirInformesNoCerradosLista = 597,
            EjecutarInformesNoCerradosInforme = 598,
            EjecutarInformesNoCerradosEscanearFichasExtras = 599,
            OcultarCamposInformesNoCerrados = 600,
            MostrarCamposInformesNoCerrados = 601,
            ConsultarObservacionesNoLevantadas = 602,
            ImprimirObservacionesNoLevantadasLista = 603,
            EjecutarObservacionesNoLevantadasVinculosFichasMedicas = 604,
            OcultarCamposObservacionesNoLevantadas = 605,
            MostrarCamposObservacionesNoLevantadas = 606,
            EjecutarProduccionServiciosResServsXArea = 607,
            EliminarFacturacion = 608,
            EjecutarRecalcularActualizarIGVMismoPrecioTarifaEspecial = 609,
            EliminarMuestrasNoRecolectadas = 610,
            GrabarCobranza = 611,
            EliminarCobranza = 612,
            GrabarDerivacionMuestrasConfirmarEntrega = 613,
            GrabarEnviarDerivacionMuestrasConfirmarEntrega = 614,
            GrabarRegistroRecoleccionVerificacionMuestra = 615,
            EnviarCargoDerivacionMuestras = 616,
            ImprimirAtencionesRegistradasHojaRuta = 617,
            ModificarResultadosInterfaceados = 618,
            DarConformidadResultados = 619,
            RevisarResultados = 620,
            GestionarResultadosConfidenciales = 621,
            AprobarResultadosPatologicos = 622,
            ConsultarFichaAlturaEstructura = 623,
            GrabarFichaAlturaEstructura = 624,
            ConsultarFichaAlturaFisica = 625,
            GrabarFichaAlturaFisica = 626,
            ConsultarFichaAltura = 627,
            GrabarFichaAltura = 628,
            ConsultarFichaAlturaGeografica = 629,
            GrabarFichaAlturaGeografica = 630,
            ConsultarFichaAudiologia = 631,
            GrabarFichaAudiologia = 632,
            ConsultarFichaDermatologia = 633,
            GrabarFichaDermatologia = 634,
            ConsultarFichaEspirometria = 635,
            GrabarFichaEspirometria = 636,
            ConsultarFichaExamenClinicoOcupacional = 637,
            GrabarFichaExamenClinicoOcupacional = 638,
            ConsultarFichaExtraDigital = 639,
            GrabarFichaExtraDigital = 640,
            ConsultarFichaFisioterapeutica = 641,
            GrabarFichaFisioterapeutica = 642,
            ConsultarFichaHistoriaClinica = 643,
            GrabarFichaHistoriaClinica = 644,
            ConsultarFichaMusculoEsqueletica = 645,
            GrabarFichaMusculoEsqueletica = 646,
            ConsultarFichaOdontologica = 647,
            GrabarFichaOdontologica = 648,
            ConsultarFichaOftalmologica = 649,
            GrabarFichaOftalmologica = 650,
            ConsultarFichaRadiografica = 651,
            GrabarFichaRadiografica = 652,
            ConsultarFichaRayosX = 653,
            GrabarFichaRayosX = 654,
            ConsultarEvaluacionFinal = 655,
            AuditarEvaluacionFinal = 656,
            ElaborarInformeEvaluacionFinal = 657,
            ConsultarConsultorio = 658,
            CrearConsultorio = 659,
            ModificarConsultorio = 660,
            ActivarConsultorio = 661,
            DesactivarConsultorio = 662,
            EliminarConsultorio = 663,
            ImprimirConsultorio = 664,
            OcultarCamposConsultorio = 665,
            MostrarCamposConsultorio = 666,
            ConsultarMensajeResultado = 741,
            OcultarCamposMensajeResultado = 742,
            MostrarCamposMensajeResultado = 743,
            CambiarPacienteOrdenFacturada = 744,
            ConsultarTipoMovimientoCaja = 745,
            CrearTipoMovimientoCaja = 746,
            ModificarTipoMovimientoCaja = 747,
            ActivarTipoMovimientoCaja = 748,
            DesactivarTipoMovimientoCaja = 749,
            EliminarTipoMovimientoCaja = 750,
            ImprimirTipoMovimientoCaja = 751,
            OcultarCamposTipoMovimientoCaja = 752,
            MostrarCamposTipoMovimientoCaja = 753,
            CajaDiariaAcceso = 754,
            ConsultarMovimientoCaja = 755,
            CrearMovimientoCaja = 756,
            ModificarMovimientoCaja = 757,
            ActivarMovimientoCaja = 758,
            DesactivarMovimientoCaja = 759,
            EliminarMovimientoCaja = 760,
            ImprimirMovimientoCaja = 761,
            OcultarCamposMovimientoCaja = 762,
            MostrarCamposMovimientoCaja = 763,
        }

        public enum SistemaNumerico
        {
            Hexadecimal = 2,
            Decimal = 611,
        }

        public static class DerivacionMuestra
        {
            public static class Estado
            {
                public const int Creado = 200001;
                public const int Enviado = 200002;
                public const int Recibido = 200003;
            }

            public static class EstadoDetalle
            {
                public const int Conforme = 190001;
                public const int NoConforme = 190002;
                public const int NoDeF = 190003;
            }
        }
    }
}
