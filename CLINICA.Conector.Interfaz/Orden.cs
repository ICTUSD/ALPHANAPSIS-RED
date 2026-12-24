using System;

namespace CLINICA.Conector.Interfaz
{
    public class Orden
    {
        private int mCodEmp;
        private int mCodSed;
        private int mCodTcl;
        private int mNumOrd;
        private int mCodMon;
        private int mTipAte;
        private int mEdaPac;
        private int mTipEnt;
        private int mId;        
        private int? mCodPac;
        private int? mCodMed;
        private int? mCodCli;
        private int? mCodDes;
        private int? mCodTCh;
        private int? mCodPue;
        private bool mRecApo;
        private bool mOfrApo;
        private bool mTieCom;
        private bool mIndReg;
        private bool mIndModOr;
        private bool mIndModOrCom;
        private bool mIndSel;
        private bool mIndMes;
        private bool mIndPrm;
        private bool mIndPro;
        private bool mIndChq;
        private bool? mTieUrg;
        private string mNomPac;
        private string mAppPac;
        private string mApmMat;
        private string mSexPac;
        private string mNroTlf;
        private string mNomMed;
        private string mAppMed;
        private string mApmMed;
        private string mRefEnt;
        private string mAudCre;
        private string mAudMod;
        private string mIndEli;
        private string mDesMon;
        private string mDsTAte;
        private string mNomCom;
        private string mDsTEnt;
        private string mMotAnu;
        private string mNcoPac;
        private string mNcoMed;
        private string mNombre;
        private string mDesTcl;
        private string mNomSed;
        private string mCorEle;
        private string mDirecc;
        private string mNroFax;
        private string mEfacPac;
        private string mEfacCl;
        private string mUsuWeb;
        private string mClaWeb;
        private string mIdeExt;
        private string mTipEda;
        private string mRetAte;
        private string mPreMed;
        private string mDesDes;
        private string mNomPro;
        private string mNomInv;
        private string mIdeEx2;
        private string mIdeEx3;
        private string mDesTCh;
        private string mDesPue;
        private decimal mFactor;
        private decimal mVVtaMO;
        private decimal mVImpMO;
        private decimal mVDscMO;
        private decimal mTipCam;
        private decimal mVVtaMN;
        private decimal mVImpMN;
        private decimal mVDscMN;
        private decimal mPrcDsc;
        private decimal mPrcImp;
        private decimal mPrcCsg;
        private decimal mVCsgMO;
        private decimal mVCsgMN;
        private decimal mPreVta;
        private DateTime mFecEnt;
        private DateTime mFecAte;
        private DateTime mFecRep;
        private DateTime? mFecNac;
        private DateTime? mFecRec;
        private DateTime? mFecTom;
        private DateTime? mFecVer;
        private DateTime? mFecEnR;
        private DateTime? mFecApr;
        private string mIdAten;
        private string mNroDId;
        private string mIdExPa;
        private string mEstRes;
        private int mCodIAM;
        private int mTieRLT;
        private int mCodSer;
        private int mNumSSe;
        private int mIdeFMe;
        private int mCODIGO;
        private int mCodGFi;
        private int mConPac;
        private int mEstCiv;
        private int mNroHVi;
        private int mNroDep;
        private int mSegSal;
        private int mSegRie;
        private int mAreTra;
        private short mIndObs;
        private int? mCodEnf;
        private int? mCodCon;
        private int? mIdeTCh;
        private bool mResLTr;
        private bool mINDPAC;
        private bool mIndCie;
        private string mNomObs;
        private string mMotObs;
        private string mDetRee;
        private string mLugTra;
        private string mCodDLT;
        private string mCodPLT;
        private string mCodTLT;
        private string mNomSer;
        private string mNomFMe;
        private string mDesEva;
        private string mCONDIC;
        private string mHAOENF;
        private string mDIAGNO;
        private string mRECOME;
        private string mComEnt;
        private string mDomFis;
        private string mNomCal;
        private string mNroCal;
        private string mNomUrb;
        private string mCodDDo;
        private string mCodPDo;
        private string mCodTDo;
        private string mGraIns;
        private string mProfes;
        private string mAltTra;
        private string mComMue;
        private byte[] mIMGFOT;
        private byte[] mIMGHUE;
        private byte[] mIMGFIR;

        public int? NTaMue { get; set; }

        public string NomMadre { get; set; }

        public int MedTra { get; set; }

        public byte[] FirMed { get; set; }

        public int PesNac { get; set; }

        public int EdaGes { get; set; }

        public string ConMed { get; set; }

        public int CodCom { get; set; }

        public string OpeRes { get; set; }

        public string ValRes { get; set; }

        public string UniExp { get; set; }

        public DateTime? FecAteN { get; set; }

        public bool IndApr { get; set; }

        public string NomObs
        {
            get
            {
                return this.mNomObs;
            }
            set
            {
                this.mNomObs = value;
            }
        }

        public int CodIAM
        {
            get
            {
                return this.mCodIAM;
            }
            set
            {
                this.mCodIAM = value;
            }
        }

        public short IndObs
        {
            get
            {
                return this.mIndObs;
            }
            set
            {
                this.mIndObs = value;
            }
        }

        public string MotObs
        {
            get
            {
                return this.mMotObs;
            }
            set
            {
                this.mMotObs = value;
            }
        }

        public string DetRee
        {
            get
            {
                return this.mDetRee;
            }
            set
            {
                this.mDetRee = value;
            }
        }

        public string LugTra
        {
            get
            {
                return this.mLugTra;
            }
            set
            {
                this.mLugTra = value;
            }
        }

        public string CodDLT
        {
            get
            {
                return this.mCodDLT;
            }
            set
            {
                this.mCodDLT = value;
            }
        }

        public string CodPLT
        {
            get
            {
                return this.mCodPLT;
            }
            set
            {
                this.mCodPLT = value;
            }
        }

        public string CodTLT
        {
            get
            {
                return this.mCodTLT;
            }
            set
            {
                this.mCodTLT = value;
            }
        }

        public bool ResLTr
        {
            get
            {
                return this.mResLTr;
            }
            set
            {
                this.mResLTr = value;
            }
        }

        public int TieRLT
        {
            get
            {
                return this.mTieRLT;
            }
            set
            {
                this.mTieRLT = value;
            }
        }

        public string DomFis
        {
            get
            {
                return this.mDomFis;
            }
            set
            {
                this.mDomFis = value;
            }
        }

        public string NomCal
        {
            get
            {
                return this.mNomCal;
            }
            set
            {
                this.mNomCal = value;
            }
        }

        public string NroCal
        {
            get
            {
                return this.mNroCal;
            }
            set
            {
                this.mNroCal = value;
            }
        }

        public string NomUrb
        {
            get
            {
                return this.mNomUrb;
            }
            set
            {
                this.mNomUrb = value;
            }
        }

        public string CodDDo
        {
            get
            {
                return this.mCodDDo;
            }
            set
            {
                this.mCodDDo = value;
            }
        }

        public string CodPDo
        {
            get
            {
                return this.mCodPDo;
            }
            set
            {
                this.mCodPDo = value;
            }
        }

        public string CodTDo
        {
            get
            {
                return this.mCodTDo;
            }
            set
            {
                this.mCodTDo = value;
            }
        }

        public string GraIns
        {
            get
            {
                return this.mGraIns;
            }
            set
            {
                this.mGraIns = value;
            }
        }

        public string Profes
        {
            get
            {
                return this.mProfes;
            }
            set
            {
                this.mProfes = value;
            }
        }

        public int EstCiv
        {
            get
            {
                return this.mEstCiv;
            }
            set
            {
                this.mEstCiv = value;
            }
        }

        public int NroHVi
        {
            get
            {
                return this.mNroHVi;
            }
            set
            {
                this.mNroHVi = value;
            }
        }

        public int NroDep
        {
            get
            {
                return this.mNroDep;
            }
            set
            {
                this.mNroDep = value;
            }
        }

        public int SegSal
        {
            get
            {
                return this.mSegSal;
            }
            set
            {
                this.mSegSal = value;
            }
        }

        public int SegRie
        {
            get
            {
                return this.mSegRie;
            }
            set
            {
                this.mSegRie = value;
            }
        }

        public int AreTra
        {
            get
            {
                return this.mAreTra;
            }
            set
            {
                this.mAreTra = value;
            }
        }

        public string AltTra
        {
            get
            {
                return this.mAltTra;
            }
            set
            {
                this.mAltTra = value;
            }
        }

        public int CodSer
        {
            get
            {
                return this.mCodSer;
            }
            set
            {
                this.mCodSer = value;
            }
        }

        public int NumSSe
        {
            get
            {
                return this.mNumSSe;
            }
            set
            {
                this.mNumSSe = value;
            }
        }

        public string NomSer
        {
            get
            {
                return this.mNomSer;
            }
            set
            {
                this.mNomSer = value;
            }
        }

        public string NomFMe
        {
            get
            {
                return this.mNomFMe;
            }
            set
            {
                this.mNomFMe = value;
            }
        }

        public string DesEva
        {
            get
            {
                return this.mDesEva;
            }
            set
            {
                this.mDesEva = value;
            }
        }

        public byte[] IMGFOT
        {
            get
            {
                return this.mIMGFOT;
            }
            set
            {
                this.mIMGFOT = value;
            }
        }

        public byte[] IMGHUE
        {
            get
            {
                return this.mIMGHUE;
            }
            set
            {
                this.mIMGHUE = value;
            }
        }

        public byte[] IMGFIR
        {
            get
            {
                return this.mIMGFIR;
            }
            set
            {
                this.mIMGFIR = value;
            }
        }

        public int IdeFMe
        {
            get
            {
                return this.mIdeFMe;
            }
            set
            {
                this.mIdeFMe = value;
            }
        }

        public string CONDIC
        {
            get
            {
                return this.mCONDIC;
            }
            set
            {
                this.mCONDIC = value;
            }
        }

        public string HAOENF
        {
            get
            {
                return this.mHAOENF;
            }
            set
            {
                this.mHAOENF = value;
            }
        }

        public string DIAGNO
        {
            get
            {
                return this.mDIAGNO;
            }
            set
            {
                this.mDIAGNO = value;
            }
        }

        public string RECOME
        {
            get
            {
                return this.mRECOME;
            }
            set
            {
                this.mRECOME = value;
            }
        }

        public int CODIGO
        {
            get
            {
                return this.mCODIGO;
            }
            set
            {
                this.mCODIGO = value;
            }
        }

        public bool INDPAC
        {
            get
            {
                return this.mINDPAC;
            }
            set
            {
                this.mINDPAC = value;
            }
        }

        public int? CodEnf
        {
            get
            {
                return this.mCodEnf;
            }
            set
            {
                this.mCodEnf = value;
            }
        }

        public int? CodCon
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

        public int CodGFi
        {
            get
            {
                return this.mCodGFi;
            }
            set
            {
                this.mCodGFi = value;
            }
        }

        public int ConPac
        {
            get
            {
                return this.mConPac;
            }
            set
            {
                this.mConPac = value;
            }
        }

        public bool IndCie
        {
            get
            {
                return this.mIndCie;
            }
            set
            {
                this.mIndCie = value;
            }
        }

        public int? IdeTCh
        {
            get
            {
                return this.mIdeTCh;
            }
            set
            {
                this.mIdeTCh = value;
            }
        }

        public Orden()
        {
            this.mCodEmp = 0;
            this.mCodSed = 0;
            this.mCodTcl = 0;
            this.mNumOrd = 0;
            this.mCodMon = 0;
            this.mTipAte = 0;
            this.mCodDes = new int?(0);
            this.mDesDes = "";
            this.mCodCli = new int?();
            this.mEdaPac = 0;
            this.mTipEnt = 0;
            this.mCodPac = new int?();
            this.mCodMed = new int?();
            this.mRecApo = false;
            this.mOfrApo = false;
            this.mIndModOr = false;
            this.mIndModOrCom = false;
            this.mNomCom = "";
            this.mDsTEnt = "";
            this.mNomPac = "";
            this.mAppPac = "";
            this.mApmMat = "";
            this.mSexPac = "";
            this.mNroTlf = "";
            this.mNomMed = "";
            this.mAppMed = "";
            this.mApmMed = "";
            this.mRefEnt = "";
            this.mAudCre = "";
            this.mAudMod = "";
            this.mDesMon = "";
            this.mDsTAte = "";
            this.mFactor = new decimal(0);
            this.mMotAnu = "";
            this.mNcoPac = "";
            this.mNcoMed = "";
            this.mId = 0;
            this.mNombre = "";
            this.mComEnt = "";
            this.mDesTcl = "";
            this.mNomSed = "";
            this.mCorEle = "";
            this.mDirecc = "";
            this.mNroFax = "";
            this.mVVtaMO = new decimal(0);
            this.mVImpMO = new decimal(0);
            this.mVDscMO = new decimal(0);
            this.mVCsgMO = new decimal(0);
            this.mTipCam = new decimal(0);
            this.mVVtaMN = new decimal(0);
            this.mVImpMN = new decimal(0);
            this.mVDscMN = new decimal(0);
            this.mVCsgMN = new decimal(0);
            this.mPrcDsc = new decimal(0);
            this.mPrcImp = new decimal(0);
            this.mPrcCsg = new decimal(0);
            this.mPreVta = new decimal(0);
            this.mEfacPac = "";
            this.mEfacCl = "";
            this.mIndSel = false;
            this.mUsuWeb = "";
            this.mClaWeb = "";
            this.mIdeExt = "";
            this.mIdeEx2 = "";
            this.mIdeEx3 = "";
            this.mTipEda = "";
            this.mRetAte = "";
            this.mIdAten = "";
            this.mNroDId = "";
            this.mTieUrg = new bool?();
            this.mIndMes = false;
            this.mIndPrm = false;
            this.mIndPro = false;
            this.mIndChq = false;
            this.mNomPro = "";
            this.mNomInv = "";
            this.mIdExPa = "";
            this.mEstRes = "";
            this.mCodTCh = new int?(0);
            this.mCodPue = new int?(0);
            this.mDesTCh = "";
            this.mDesPue = "";
            this.EstCiv = 0;
            this.NroHVi = 0;
            this.NroDep = 0;
            this.SegSal = 0;
            this.SegRie = 0;
            this.IndApr = true;
            this.mNomObs = "";
            this.mMotObs = "";
            this.mDetRee = "";
            this.mLugTra = "";
            this.mCodDLT = "";
            this.mCodPLT = "";
            this.mCodTLT = "";
            this.mNomSer = "";
            this.mNomFMe = "";
            this.mDesEva = "";
            this.mCONDIC = "";
            this.mHAOENF = "";
            this.mDIAGNO = "";
            this.mRECOME = "";
            this.mComEnt = "";
            this.mDomFis = "";
            this.mNomCal = "";
            this.mNroCal = "";
            this.mNomUrb = "";
            this.mCodDDo = "";
            this.mCodPDo = "";
            this.mCodTDo = "";
            this.mGraIns = "";
            this.mProfes = "";
            this.mAltTra = "";
            this.mComMue = "";
        }

        public string ComMue
        {
            get
            {
                return this.mComMue;
            }
            set
            {
                this.mComMue = value;
            }
        }

        public int CodEmp
        {
            get
            {
                return this.mCodEmp;
            }
            set
            {
                this.mCodEmp = value;
            }
        }

        public int CodSed
        {
            get
            {
                return this.mCodSed;
            }
            set
            {
                this.mCodSed = value;
            }
        }

        public int CodTcl
        {
            get
            {
                return this.mCodTcl;
            }
            set
            {
                this.mCodTcl = value;
            }
        }

        public int? CodDes
        {
            get
            {
                return this.mCodDes;
            }
            set
            {
                this.mCodDes = value;
            }
        }

        public string DesDes
        {
            get
            {
                return this.mDesDes;
            }
            set
            {
                this.mDesDes = value;
            }
        }

        public int NumOrd
        {
            get
            {
                return this.mNumOrd;
            }
            set
            {
                this.mNumOrd = value;
            }
        }

        public int CodMon
        {
            get
            {
                return this.mCodMon;
            }
            set
            {
                this.mCodMon = value;
            }
        }

        public int TipAte
        {
            get
            {
                return this.mTipAte;
            }
            set
            {
                this.mTipAte = value;
            }
        }

        public int? CodCli
        {
            get
            {
                return this.mCodCli;
            }
            set
            {
                this.mCodCli = value;
            }
        }

        public int? CodPac
        {
            get
            {
                return this.mCodPac;
            }
            set
            {
                this.mCodPac = value;
            }
        }

        public int? CodMed
        {
            get
            {
                return this.mCodMed;
            }
            set
            {
                this.mCodMed = value;
            }
        }

        public int EdaPac
        {
            get
            {
                return this.mEdaPac;
            }
            set
            {
                this.mEdaPac = value;
            }
        }

        public int TipEnt
        {
            get
            {
                return this.mTipEnt;
            }
            set
            {
                this.mTipEnt = value;
            }
        }

        public bool RecApo
        {
            get
            {
                return this.mRecApo;
            }
            set
            {
                this.mRecApo = value;
            }
        }

        public bool OfrApo
        {
            get
            {
                return this.mOfrApo;
            }
            set
            {
                this.mOfrApo = value;
            }
        }

        public bool TieCom
        {
            get
            {
                return this.mTieCom;
            }
            set
            {
                this.mTieCom = value;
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

        public string NomPac
        {
            get
            {
                return this.mNomPac;
            }
            set
            {
                this.mNomPac = value;
            }
        }

        public string AppPac
        {
            get
            {
                return this.mAppPac;
            }
            set
            {
                this.mAppPac = value;
            }
        }

        public string ApmMat
        {
            get
            {
                return this.mApmMat;
            }
            set
            {
                this.mApmMat = value;
            }
        }

        public string SexPac
        {
            get
            {
                return this.mSexPac;
            }
            set
            {
                this.mSexPac = value;
            }
        }

        public string NroTlf
        {
            get
            {
                return this.mNroTlf;
            }
            set
            {
                this.mNroTlf = value;
            }
        }

        public string PreMed
        {
            get
            {
                return this.mPreMed;
            }
            set
            {
                this.mPreMed = value;
            }
        }

        public string NomMed
        {
            get
            {
                return this.mNomMed;
            }
            set
            {
                this.mNomMed = value;
            }
        }

        public string AppMed
        {
            get
            {
                return this.mAppMed;
            }
            set
            {
                this.mAppMed = value;
            }
        }

        public string ApmMed
        {
            get
            {
                return this.mApmMed;
            }
            set
            {
                this.mApmMed = value;
            }
        }

        public string RefEnt
        {
            get
            {
                return this.mRefEnt;
            }
            set
            {
                this.mRefEnt = value;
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

        public decimal Factor
        {
            get
            {
                return this.mFactor;
            }
            set
            {
                this.mFactor = value;
            }
        }

        public DateTime FecEnt
        {
            get
            {
                return this.mFecEnt;
            }
            set
            {
                this.mFecEnt = value;
            }
        }

        public string ComEnt
        {
            get
            {
                return this.mComEnt;
            }
            set
            {
                this.mComEnt = value;
            }
        }

        public DateTime FecAte
        {
            get
            {
                return this.mFecAte;
            }
            set
            {
                this.mFecAte = value;
            }
        }

        public DateTime? FecRec
        {
            get
            {
                return this.mFecRec;
            }
            set
            {
                this.mFecRec = value;
            }
        }

        public DateTime? FecApr
        {
            get
            {
                return this.mFecApr;
            }
            set
            {
                this.mFecApr = value;
            }
        }

        public DateTime FecRep
        {
            get
            {
                return this.mFecRep;
            }
            set
            {
                this.mFecRep = value;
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

        public bool IndPro
        {
            get
            {
                return this.mIndPro;
            }
            set
            {
                this.mIndPro = value;
            }
        }

        public bool IndModOrden
        {
            get
            {
                return this.mIndModOr;
            }
            set
            {
                this.mIndModOr = value;
            }
        }

        public bool IndModOrdenComentario
        {
            get
            {
                return this.mIndModOrCom;
            }
            set
            {
                this.mIndModOrCom = value;
            }
        }

        public DateTime? FecNac
        {
            get
            {
                return this.mFecNac;
            }
            set
            {
                this.mFecNac = value;
            }
        }

        public string DesMon
        {
            get
            {
                return this.mDesMon;
            }
            set
            {
                this.mDesMon = value;
            }
        }

        public string DsTAte
        {
            get
            {
                return this.mDsTAte;
            }
            set
            {
                this.mDsTAte = value;
            }
        }

        public string NomCom
        {
            get
            {
                return this.mNomCom;
            }
            set
            {
                this.mNomCom = value;
            }
        }

        public string DsTEnt
        {
            get
            {
                return this.mDsTEnt;
            }
            set
            {
                this.mDsTEnt = value;
            }
        }

        public string MotAnu
        {
            get
            {
                return this.mMotAnu;
            }
            set
            {
                this.mMotAnu = value;
            }
        }

        public string NcoPac
        {
            get
            {
                return this.mNcoPac;
            }
            set
            {
                this.mNcoPac = value;
            }
        }

        public string NcoMed
        {
            get
            {
                return this.mNcoMed;
            }
            set
            {
                this.mNcoMed = value;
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

        public string DesTcl
        {
            get
            {
                return this.mDesTcl;
            }
            set
            {
                this.mDesTcl = value;
            }
        }

        public string NomSed
        {
            get
            {
                return this.mNomSed;
            }
            set
            {
                this.mNomSed = value;
            }
        }

        public string CorEle
        {
            get
            {
                return this.mCorEle;
            }
            set
            {
                this.mCorEle = value;
            }
        }

        public string NroFax
        {
            get
            {
                return this.mNroFax;
            }
            set
            {
                this.mNroFax = value;
            }
        }

        public string Direcc
        {
            get
            {
                return this.mDirecc;
            }
            set
            {
                this.mDirecc = value;
            }
        }

        public decimal VVtaMO
        {
            get
            {
                return this.mVVtaMO;
            }
            set
            {
                this.mVVtaMO = value;
            }
        }

        public decimal VImpMO
        {
            get
            {
                return this.mVImpMO;
            }
            set
            {
                this.mVImpMO = value;
            }
        }

        public decimal VDscMO
        {
            get
            {
                return this.mVDscMO;
            }
            set
            {
                this.mVDscMO = value;
            }
        }

        public decimal TipCam
        {
            get
            {
                return this.mTipCam;
            }
            set
            {
                this.mTipCam = value;
            }
        }

        public decimal VVtaMN
        {
            get
            {
                return this.mVVtaMN;
            }
            set
            {
                this.mVVtaMN = value;
            }
        }

        public decimal VImpMN
        {
            get
            {
                return this.mVImpMN;
            }
            set
            {
                this.mVImpMN = value;
            }
        }

        public decimal VDscMN
        {
            get
            {
                return this.mVDscMN;
            }
            set
            {
                this.mVDscMN = value;
            }
        }

        public decimal PrcDsc
        {
            get
            {
                return this.mPrcDsc;
            }
            set
            {
                this.mPrcDsc = value;
            }
        }

        public decimal PrcImp
        {
            get
            {
                return this.mPrcImp;
            }
            set
            {
                this.mPrcImp = value;
            }
        }

        public decimal PrcCsg
        {
            get
            {
                return this.mPrcCsg;
            }
            set
            {
                this.mPrcCsg = value;
            }
        }

        public decimal VCsgMO
        {
            get
            {
                return this.mVCsgMO;
            }
            set
            {
                this.mVCsgMO = value;
            }
        }

        public decimal VCsgMN
        {
            get
            {
                return this.mVCsgMN;
            }
            set
            {
                this.mVCsgMN = value;
            }
        }

        public decimal PreVta
        {
            get
            {
                return this.mPreVta;
            }
            set
            {
                this.mPreVta = value;
            }
        }

        public string EFacPa
        {
            get
            {
                return this.mEfacPac;
            }
            set
            {
                this.mEfacPac = value;
            }
        }

        public string EFacCl
        {
            get
            {
                return this.mEfacCl;
            }
            set
            {
                this.mEfacCl = value;
            }
        }

        public bool IndSel
        {
            get
            {
                return this.mIndSel;
            }
            set
            {
                this.mIndSel = value;
            }
        }

        public string UsuWeb
        {
            get
            {
                return this.mUsuWeb;
            }
            set
            {
                this.mUsuWeb = value;
            }
        }

        public string ClaWeb
        {
            get
            {
                return this.mClaWeb;
            }
            set
            {
                this.mClaWeb = value;
            }
        }

        public string IdeExt
        {
            get
            {
                return this.mIdeExt;
            }
            set
            {
                this.mIdeExt = value;
            }
        }

        public string IdeEx2
        {
            get
            {
                return this.mIdeEx2;
            }
            set
            {
                this.mIdeEx2 = value;
            }
        }

        public string IdeEx3
        {
            get
            {
                return this.mIdeEx3;
            }
            set
            {
                this.mIdeEx3 = value;
            }
        }

        public string TipEda
        {
            get
            {
                return this.mTipEda;
            }
            set
            {
                this.mTipEda = value;
            }
        }

        public string RetAte
        {
            get
            {
                return this.mRetAte;
            }
            set
            {
                this.mRetAte = value;
            }
        }

        public string IdAten
        {
            get
            {
                return this.mIdAten;
            }
            set
            {
                this.mIdAten = value;
            }
        }

        public string NroDId
        {
            get
            {
                return this.mNroDId;
            }
            set
            {
                this.mNroDId = value;
            }
        }

        public bool? TieUrg
        {
            get
            {
                return this.mTieUrg;
            }
            set
            {
                this.mTieUrg = value;
            }
        }

        public bool IndMes
        {
            get
            {
                return this.mIndMes;
            }
            set
            {
                this.mIndMes = value;
            }
        }

        public bool IndPrm
        {
            get
            {
                return this.mIndPrm;
            }
            set
            {
                this.mIndPrm = value;
            }
        }

        public string NomPro
        {
            get
            {
                return this.mNomPro;
            }
            set
            {
                this.mNomPro = value;
            }
        }

        public string NomInv
        {
            get
            {
                return this.mNomInv;
            }
            set
            {
                this.mNomInv = value;
            }
        }

        public DateTime? FecTom
        {
            get
            {
                return this.mFecTom;
            }
            set
            {
                this.mFecTom = value;
            }
        }

        public DateTime? FecVer
        {
            get
            {
                return this.mFecVer;
            }
            set
            {
                this.mFecVer = value;
            }
        }

        public DateTime? FecEnR
        {
            get
            {
                return this.mFecEnR;
            }
            set
            {
                this.mFecEnR = value;
            }
        }

        public string IdExPa
        {
            get
            {
                return this.mIdExPa;
            }
            set
            {
                this.mIdExPa = value;
            }
        }

        public string EstRes
        {
            get
            {
                return this.mEstRes;
            }
            set
            {
                this.mEstRes = value;
            }
        }

        public int? CodTCh
        {
            get
            {
                return this.mCodTCh;
            }
            set
            {
                this.mCodTCh = value;
            }
        }

        public int? CodPue
        {
            get
            {
                return this.mCodPue;
            }
            set
            {
                this.mCodPue = value;
            }
        }

        public bool IndChq
        {
            get
            {
                return this.mIndChq;
            }
            set
            {
                this.mIndChq = value;
            }
        }

        public string DesTCh
        {
            get
            {
                return this.mDesTCh;
            }
            set
            {
                this.mDesTCh = value;
            }
        }

        public string DesPue
        {
            get
            {
                return this.mDesPue;
            }
            set
            {
                this.mDesPue = value;
            }
        }

        public class DatosFiliacion
        {
            public string AppPac { get; set; }

            public string ApmPac { get; set; }

            public string NomPac { get; set; }

            public string SexPac { get; set; }

            public string EstCiv { get; set; }

            public DateTime FecNac { get; set; }

            public string Religi { get; set; }

            public string TipDId { get; set; }

            public string NroDId { get; set; }

            public string GruSan { get; set; }

            public string FactRH { get; set; }

            public string AreTra { get; set; }

            public string AltTra { get; set; }

            public string LugTra { get; set; }

            public bool ResLTr { get; set; }

            public string DepEmp { get; set; }

            public string ProEmp { get; set; }

            public string DisEmp { get; set; }

            public int TieRLT { get; set; }

            public string DomFis { get; set; }

            public string NomCal { get; set; }

            public string NroCal { get; set; }

            public string NomUrb { get; set; }

            public string DepPer { get; set; }

            public string ProPer { get; set; }

            public string DisPer { get; set; }

            public string GraIns { get; set; }

            public string Profes { get; set; }

            public int NroHVi { get; set; }

            public int NroDep { get; set; }

            public string SegSal { get; set; }

            public string SegRie { get; set; }

            public string CorEle { get; set; }

            public byte[] ImgFot { get; set; }

            public byte[] ImgHue { get; set; }

            public byte[] ImgFir { get; set; }
        }

        public class OrdenxComponente
        {
            private int? mIdEqui;
            private int? mOriRes;
            private int? mCodMue;
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSse;
            private int mNumSco;
            private int mCodCom;
            private int mModIng;
            private int mTipDat;
            private int mCodVal;
            private int mCodSer;
            private int mCanRep;
            private string mOpeRes;
            private string mOpeRes_A;
            private string mValRes;
            private string mValRes_A;
            private string mValFmt;
            private string mRefNor;
            private string mAudCre;
            private string mAudMod;
            private string mNomCom;
            private string mUniExp;
            private string mForDat;
            private string mAbrevi;
            private string mForMul;
            private string mValIng;
            private string mNomSer;
            private string mIdTest;
            private string mCodCEx;
            private bool mIndNor;
            private bool mIndReg;
            private bool mConIng;
            private bool mAleano;
            private bool mIndModOrdenxComponente;
            private bool mIndExc;
            private bool mIndTra;
            private bool mIndCri;
            private DateTime mFecAte;
            private byte[] mValImg;
            private byte[] mValImg_A;
            private string mComEnt;

            public OrdenxComponente()
            {
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSse = 0;
                this.mNumSco = 0;
                this.mCodCom = 0;
                this.mOpeRes = "";
                this.mOpeRes_A = "";
                this.mValRes = "";
                this.mValRes_A = "";
                this.mValFmt = "";
                this.mRefNor = "";
                this.mAudCre = "";
                this.mAudMod = "";
                this.mIndNor = false;
                this.mIndCri = false;
                this.mIndReg = false;
                this.mNomCom = "";
                this.mComEnt = "";
                this.mModIng = 0;
                this.mTipDat = 0;
                this.mUniExp = "";
                this.mForDat = "";
                this.mConIng = false;
                this.mAleano = false;
                this.mIndModOrdenxComponente = false;
                this.mAbrevi = "";
                this.mForMul = "";
                this.mValIng = "";
                this.mCodVal = 0;
                this.mCodSer = 0;
                this.mNomSer = "";
                this.mIndExc = false;
                this.mCanRep = 0;
                this.mIndTra = false;
                this.mOriRes = new int?(140001);
                this.mIdEqui = new int?();
                this.mIdTest = "";
                this.mValImg = (byte[])null;
                this.mValImg_A = (byte[])null;
                this.mCodCEx = "";
                this.IndRep = false;
                this.ValPre = "";
                this.mCodMue = new int?();
            }

            public bool IndRep { get; set; }

            public string ValPre { get; set; }

            public byte[] ValImg
            {
                get
                {
                    return this.mValImg;
                }
                set
                {
                    this.mValImg = value;
                }
            }

            public byte[] ValImg_A
            {
                get
                {
                    return this.mValImg_A;
                }
                set
                {
                    this.mValImg_A = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSco
            {
                get
                {
                    return this.mNumSco;
                }
                set
                {
                    this.mNumSco = value;
                }
            }

            public int NumSse
            {
                get
                {
                    return this.mNumSse;
                }
                set
                {
                    this.mNumSse = value;
                }
            }

            public int CodCom
            {
                get
                {
                    return this.mCodCom;
                }
                set
                {
                    this.mCodCom = value;
                }
            }

            public string OpeRes
            {
                get
                {
                    return this.mOpeRes;
                }
                set
                {
                    this.mOpeRes = value;
                }
            }

            public string CodCEx
            {
                get
                {
                    return this.mCodCEx;
                }
                set
                {
                    this.mCodCEx = value;
                }
            }

            public string OpeRes_A
            {
                get
                {
                    return this.mOpeRes_A;
                }
                set
                {
                    this.mOpeRes_A = value;
                }
            }

            public string ValRes
            {
                get
                {
                    return this.mValRes;
                }
                set
                {
                    this.mValRes = value;
                }
            }

            public string ValRes_A
            {
                get
                {
                    return this.mValRes_A;
                }
                set
                {
                    this.mValRes_A = value;
                }
            }

            public string ValFmt
            {
                get
                {
                    return this.mValFmt;
                }
                set
                {
                    this.mValFmt = value;
                }
            }

            public string RefNor
            {
                get
                {
                    return this.mRefNor;
                }
                set
                {
                    this.mRefNor = value;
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

            public bool IndNor
            {
                get
                {
                    return this.mIndNor;
                }
                set
                {
                    this.mIndNor = value;
                }
            }

            public bool IndCri
            {
                get
                {
                    return this.mIndCri;
                }
                set
                {
                    this.mIndCri = value;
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

            public string ComEnt
            {
                get
                {
                    return this.mComEnt;
                }
                set
                {
                    this.mComEnt = value;
                }
            }

            public string NomCom
            {
                get
                {
                    return this.mNomCom;
                }
                set
                {
                    this.mNomCom = value;
                }
            }

            public int ModIng
            {
                get
                {
                    return this.mModIng;
                }
                set
                {
                    this.mModIng = value;
                }
            }

            public int TipDat
            {
                get
                {
                    return this.mTipDat;
                }
                set
                {
                    this.mTipDat = value;
                }
            }

            public string UniExp
            {
                get
                {
                    return this.mUniExp;
                }
                set
                {
                    this.mUniExp = value;
                }
            }

            public string ForDat
            {
                get
                {
                    return this.mForDat;
                }
                set
                {
                    this.mForDat = value;
                }
            }

            public bool ConIng
            {
                get
                {
                    return this.mConIng;
                }
                set
                {
                    this.mConIng = value;
                }
            }

            public bool Aleano
            {
                get
                {
                    return this.mAleano;
                }
                set
                {
                    this.mAleano = value;
                }
            }

            public bool IndModOrdenxComponente
            {
                get
                {
                    return this.mIndModOrdenxComponente;
                }
                set
                {
                    this.mIndModOrdenxComponente = value;
                }
            }

            public DateTime FecAte
            {
                get
                {
                    return this.mFecAte;
                }
                set
                {
                    this.mFecAte = value;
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

            public string ForMul
            {
                get
                {
                    return this.mForMul;
                }
                set
                {
                    this.mForMul = value;
                }
            }

            public string ValIng
            {
                get
                {
                    return this.mValIng;
                }
                set
                {
                    this.mValIng = value;
                }
            }

            public int CodVal
            {
                get
                {
                    return this.mCodVal;
                }
                set
                {
                    this.mCodVal = value;
                }
            }

            public int CodSer
            {
                get
                {
                    return this.mCodSer;
                }
                set
                {
                    this.mCodSer = value;
                }
            }

            public string NomSer
            {
                get
                {
                    return this.mNomSer;
                }
                set
                {
                    this.mNomSer = value;
                }
            }

            public bool IndExc
            {
                get
                {
                    return this.mIndExc;
                }
                set
                {
                    this.mIndExc = value;
                }
            }

            public int CanRep
            {
                get
                {
                    return this.mCanRep;
                }
                set
                {
                    this.mCanRep = value;
                }
            }

            public bool IndTra
            {
                get
                {
                    return this.mIndTra;
                }
                set
                {
                    this.mIndTra = value;
                }
            }

            public int? OriRes
            {
                get
                {
                    return this.mOriRes;
                }
                set
                {
                    this.mOriRes = value;
                }
            }

            public int? IdEqui
            {
                get
                {
                    return this.mIdEqui;
                }
                set
                {
                    this.mIdEqui = value;
                }
            }

            public int? CodMue
            {
                get
                {
                    return this.mCodMue;
                }
                set
                {
                    this.mCodMue = value;
                }
            }

            public string IdTest
            {
                get
                {
                    return this.mIdTest;
                }
                set
                {
                    this.mIdTest = value;
                }
            }
        }

        public class OrdenxMuestra
        {
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSMu;
            private int mCodMue;
            private int mEstMue;
            private int mEstMue_A;
            private int mConUsu;
            private int mConUsu_A;
            private string mAudCre;
            private string mAudMod;
            private string mIndEli;
            private string mNomMue;
            private string mDsEstM;
            private string mDsERec;
            private string mMotNoc;
            private string mAccNoc;
            private string mNomMue_A;
            private string mHorRec;
            private string mHorCon;
            private string mNomCom;
            private string mNomTMu;
            private bool mTieCom;
            private bool mIndReg;
            private bool mIndModOrdenxMuestra;
            private bool mIndModOrdenxMuestraComentario;
            private bool mEstRec;
            private bool mEstRec_A;
            private bool mTieMon;
            private bool mTieAcn;
            private bool mIndSel;
            private bool mMueExc;
            private DateTime? mFecRec;
            private DateTime? mFecRec_A;
            private DateTime? mFecCon;
            private DateTime? mFecCon_A;
            private DateTime? mFecTMu;
            private int? mCodUsr;
            private int? mCodUsr_A;
            private int? mCodTMu;
            private string mComEnt;
            private string mComEnt_A;
            private string mMotNoc_A;
            private string mAccNoc_A;

            public OrdenxMuestra()
            {
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSMu = 0;
                this.mCodMue = 0;
                this.mEstMue = 0;
                this.mEstMue_A = 0;
                this.mAudCre = "";
                this.mAudMod = "";
                this.TieCom = false;
                this.mIndReg = false;
                this.mNomMue = "";
                this.mNomMue_A = "";
                this.mDsEstM = "";
                this.mComEnt = "";
                this.mIndModOrdenxMuestra = false;
                this.mIndModOrdenxMuestraComentario = false;
                this.mFecRec = new DateTime?();
                this.mFecRec_A = new DateTime?();
                this.mEstRec = false;
                this.mEstRec_A = false;
                this.mConUsu = 0;
                this.mConUsu_A = 0;
                this.mAccNoc_A = "";
                this.mAccNoc = "";
                this.mMotNoc = "";
                this.mMotNoc_A = "";
                this.mFecCon = new DateTime?();
                this.mFecCon_A = new DateTime?();
                this.mTieMon = false;
                this.mTieAcn = false;
                this.mHorRec = "00:00";
                this.mHorCon = "00:00";
                this.mCodUsr = new int?(0);
                this.mCodUsr_A = new int?(0);
                this.mNomCom = "";
                this.mIndSel = false;
                this.mMueExc = false;
                this.mFecTMu = new DateTime?();
                this.mCodTMu = new int?();
                this.mNomTMu = "";
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSMu
            {
                get
                {
                    return this.mNumSMu;
                }
                set
                {
                    this.mNumSMu = value;
                }
            }

            public int CodMue
            {
                get
                {
                    return this.mCodMue;
                }
                set
                {
                    this.mCodMue = value;
                }
            }

            public int EstMue
            {
                get
                {
                    return this.mEstMue;
                }
                set
                {
                    this.mEstMue = value;
                }
            }

            public int EstMue_A
            {
                get
                {
                    return this.mEstMue_A;
                }
                set
                {
                    this.mEstMue_A = value;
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

            public bool TieCom
            {
                get
                {
                    return this.mTieCom;
                }
                set
                {
                    this.mTieCom = value;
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

            public string ComEnt
            {
                get
                {
                    return this.mComEnt;
                }
                set
                {
                    this.mComEnt = value;
                }
            }

            public string ComEnt_A
            {
                get
                {
                    return this.mComEnt_A;
                }
                set
                {
                    this.mComEnt_A = value;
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

            public string NomMue
            {
                get
                {
                    return this.mNomMue;
                }
                set
                {
                    this.mNomMue = value;
                }
            }

            public string NomMue_A
            {
                get
                {
                    return this.mNomMue_A;
                }
                set
                {
                    this.mNomMue_A = value;
                }
            }

            public string DsEstM
            {
                get
                {
                    return this.mDsEstM;
                }
                set
                {
                    this.mDsEstM = value;
                }
            }

            public bool IndModOrdenxMuestra
            {
                get
                {
                    return this.mIndModOrdenxMuestra;
                }
                set
                {
                    this.mIndModOrdenxMuestra = value;
                }
            }

            public bool IndModOrdenxMuestraComentario
            {
                get
                {
                    return this.mIndModOrdenxMuestraComentario;
                }
                set
                {
                    this.mIndModOrdenxMuestraComentario = value;
                }
            }

            public DateTime? FecRec
            {
                get
                {
                    return this.mFecRec;
                }
                set
                {
                    this.mFecRec = value;
                }
            }

            public DateTime? FecRec_A
            {
                get
                {
                    return this.mFecRec_A;
                }
                set
                {
                    this.mFecRec_A = value;
                }
            }

            public bool EstRec
            {
                get
                {
                    return this.mEstRec;
                }
                set
                {
                    this.mEstRec = value;
                }
            }

            public bool EstRec_A
            {
                get
                {
                    return this.mEstRec_A;
                }
                set
                {
                    this.mEstRec_A = value;
                }
            }

            public string DsERec
            {
                get
                {
                    return this.mDsERec;
                }
                set
                {
                    this.mDsERec = value;
                }
            }

            public int ConUsu
            {
                get
                {
                    return this.mConUsu;
                }
                set
                {
                    this.mConUsu = value;
                }
            }

            public int ConUsu_A
            {
                get
                {
                    return this.mConUsu_A;
                }
                set
                {
                    this.mConUsu_A = value;
                }
            }

            public string MotNoc
            {
                get
                {
                    return this.mMotNoc;
                }
                set
                {
                    this.mMotNoc = value;
                }
            }

            public string MotNoc_A
            {
                get
                {
                    return this.mMotNoc_A;
                }
                set
                {
                    this.mMotNoc_A = value;
                }
            }

            public string AccNoc
            {
                get
                {
                    return this.mAccNoc;
                }
                set
                {
                    this.mAccNoc = value;
                }
            }

            public string AccNoc_A
            {
                get
                {
                    return this.mAccNoc_A;
                }
                set
                {
                    this.mAccNoc_A = value;
                }
            }

            public DateTime? FecCon
            {
                get
                {
                    return this.mFecCon;
                }
                set
                {
                    this.mFecCon = value;
                }
            }

            public DateTime? FecCon_A
            {
                get
                {
                    return this.mFecCon_A;
                }
                set
                {
                    this.mFecCon_A = value;
                }
            }

            public bool TieMon
            {
                get
                {
                    return this.mTieMon;
                }
                set
                {
                    this.mTieMon = value;
                }
            }

            public bool TieAcn
            {
                get
                {
                    return this.mTieAcn;
                }
                set
                {
                    this.mTieAcn = value;
                }
            }

            public string HorRec
            {
                get
                {
                    return this.mHorRec;
                }
                set
                {
                    this.mHorRec = value;
                }
            }

            public string HorCon
            {
                get
                {
                    return this.mHorCon;
                }
                set
                {
                    this.mHorCon = value;
                }
            }

            public int? CodUsr
            {
                get
                {
                    return this.mCodUsr;
                }
                set
                {
                    this.mCodUsr = value;
                }
            }

            public int? CodUsr_A
            {
                get
                {
                    return this.mCodUsr_A;
                }
                set
                {
                    this.mCodUsr_A = value;
                }
            }

            public string NomCom
            {
                get
                {
                    return this.mNomCom;
                }
                set
                {
                    this.mNomCom = value;
                }
            }

            public bool IndSel
            {
                get
                {
                    return this.mIndSel;
                }
                set
                {
                    this.mIndSel = value;
                }
            }

            public bool MueExc
            {
                get
                {
                    return this.mMueExc;
                }
                set
                {
                    this.mMueExc = value;
                }
            }

            public DateTime? FecTMu
            {
                get
                {
                    return this.mFecTMu;
                }
                set
                {
                    this.mFecTMu = value;
                }
            }

            public string NomTMu
            {
                get
                {
                    return this.mNomTMu;
                }
                set
                {
                    this.mNomTMu = value;
                }
            }

            public int? CodTMu
            {
                get
                {
                    return this.mCodTMu;
                }
                set
                {
                    this.mCodTMu = value;
                }
            }
        }

        public class OrdenxServicio
        {
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSee;
            private int mCodSer;
            private int mEstRes;
            private int mCodTse;
            private int mOrdSer;
            private int mCodSeP;
            private int mCanSer;
            private int mNumSeeF;
            private int mCodEsp;
            private int mTieEnt;
            private bool mIndUrd;
            private bool mTieCom;
            private bool mIndReg;
            private bool mIndModOrdenxServicio;
            private bool mIndOrdenxServicioComentario;
            private bool mTieMre;
            private bool mTieRre;
            private bool mIndSel;
            private DateTime? mFecEnt;
            private DateTime? mFecEnt_Orden;
            private string mCodExt;
            private string mAudCre;
            private string mAudMod;
            private string mIndEli;
            private string mNomSer;
            private string mDsERes;
            private string mDsEEnt;
            private string mMotAnu;
            private string mDsIUrd;
            private string mNomSeA;
            private string mMotRec;
            private string mResRec;
            private string mAudEnt;
            private string mAudCon;
            private string mAudApr;
            private string mAudRev;
            private string mAudImp;
            private string mHorEnt;
            private string mNCoPac;
            private string mNCoMed;
            private string mNomSed;
            private string mDesTCl;
            private string mNomAre;
            private string mCodSEx;
            private string mNomEsp;
            private string mCodSE3;
            private int? mEstEnt;
            private int? mCodSeg;
            private decimal mVvtaMo;
            private decimal mVImpMo;
            private decimal mVPreVta;
            private decimal? mUnidad;
            private DateTime mFecAte;
            private int? mCodEmS;
            private int? mCodSeS;
            private int? mCodTcS;
            private int? mNumOrS;
            private int? mNumSsS;
            private int? mCodAre;
            private bool mIndPaq;
            private bool mProExt;
            private string mComEnt;

            public string NomFMe { get; set; }

            public int NumSSe { get; set; }

            public OrdenxServicio()
            {
                this.mCodEmp = 0;
                this.mTieEnt = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSee = 0;
                this.mCodSer = 0;
                this.mEstRes = 0;
                this.mEstEnt = new int?(0);
                this.mIndUrd = false;
                this.mTieCom = false;
                this.mIndReg = false;
                this.mAudCre = "";
                this.mAudMod = "";
                this.mCodTse = 0;
                this.mNomSer = "";
                this.mIndModOrdenxServicio = false;
                this.mIndOrdenxServicioComentario = false;
                this.mDsERes = "";
                this.mDsEEnt = "";
                this.EstEnt = new int?();
                this.mMotAnu = "";
                this.mNomSeA = "";
                this.mDsIUrd = "";
                this.mTieMre = false;
                this.mTieRre = false;
                this.mMotRec = "";
                this.mResRec = "";
                this.mComEnt = "";
                this.mFecEnt = new DateTime?();
                this.mAudEnt = "";
                this.mAudCon = "";
                this.mAudApr = "";
                this.mAudRev = "";
                this.mAudImp = "";
                this.mVImpMo = new decimal(0);
                this.mVPreVta = new decimal(0);
                this.mVvtaMo = new decimal(0);
                this.mUnidad = new decimal?();
                this.mOrdSer = 0;
                this.mCodSeg = new int?();
                this.mHorEnt = "00:00";
                this.mIndSel = false;
                this.mNCoPac = "";
                this.mNCoMed = "";
                this.mFecEnt_Orden = new DateTime?();
                this.mNomSed = "";
                this.mDesTCl = "";
                this.mCodEmS = new int?();
                this.mCodSeS = new int?();
                this.mCodTcS = new int?();
                this.mNumOrS = new int?();
                this.mNumSsS = new int?();
                this.mCodSeP = 0;
                this.mIndPaq = false;
                this.mCanSer = 0;
                this.mNumSeeF = 0;
                this.mCodAre = new int?();
                this.mNomAre = "";
                this.mCodSEx = "";
                this.mCodSE3 = "";
                this.mProExt = false;
                this.mCodEsp = 0;
                this.mNomEsp = "";
                this.mCodExt = "";
            }

            public string CodExt
            {
                get
                {
                    return this.mCodExt;
                }
                set
                {
                    this.mCodExt = value;
                }
            }

            public bool ProExt
            {
                get
                {
                    return this.mProExt;
                }
                set
                {
                    this.mProExt = value;
                }
            }

            public int TieEnt
            {
                get
                {
                    return this.mTieEnt;
                }
                set
                {
                    this.mTieEnt = value;
                }
            }

            public string CodSE3
            {
                get
                {
                    return this.mCodSE3;
                }
                set
                {
                    this.mCodSE3 = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int CodEsp
            {
                get
                {
                    return this.mCodEsp;
                }
                set
                {
                    this.mCodEsp = value;
                }
            }

            public int NumSee
            {
                get
                {
                    return this.mNumSee;
                }
                set
                {
                    this.mNumSee = value;
                }
            }

            public int NumSeeF
            {
                get
                {
                    return this.mNumSeeF;
                }
                set
                {
                    this.mNumSeeF = value;
                }
            }

            public int CodSer
            {
                get
                {
                    return this.mCodSer;
                }
                set
                {
                    this.mCodSer = value;
                }
            }

            public int EstRes
            {
                get
                {
                    return this.mEstRes;
                }
                set
                {
                    this.mEstRes = value;
                }
            }

            public int? EstEnt
            {
                get
                {
                    return this.mEstEnt;
                }
                set
                {
                    this.mEstEnt = value;
                }
            }

            public bool IndUrd
            {
                get
                {
                    return this.mIndUrd;
                }
                set
                {
                    this.mIndUrd = value;
                }
            }

            public bool TieCom
            {
                get
                {
                    return this.mTieCom;
                }
                set
                {
                    this.mTieCom = value;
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

            public DateTime? FecEnt
            {
                get
                {
                    return this.mFecEnt;
                }
                set
                {
                    this.mFecEnt = value;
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

            public string ComEnt
            {
                get
                {
                    return this.mComEnt;
                }
                set
                {
                    this.mComEnt = value;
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

            public int CodTse
            {
                get
                {
                    return this.mCodTse;
                }
                set
                {
                    this.mCodTse = value;
                }
            }

            public string NomSer
            {
                get
                {
                    return this.mNomSer;
                }
                set
                {
                    this.mNomSer = value;
                }
            }

            public string CodSEx
            {
                get
                {
                    return this.mCodSEx;
                }
                set
                {
                    this.mCodSEx = value;
                }
            }

            public bool IndModOrdenxServicio
            {
                get
                {
                    return this.mIndModOrdenxServicio;
                }
                set
                {
                    this.mIndModOrdenxServicio = value;
                }
            }

            public bool IndModOrdenxServicioComentario
            {
                get
                {
                    return this.mIndOrdenxServicioComentario;
                }
                set
                {
                    this.mIndOrdenxServicioComentario = value;
                }
            }

            public string DsERes
            {
                get
                {
                    return this.mDsERes;
                }
                set
                {
                    this.mDsERes = value;
                }
            }

            public string DsEEnt
            {
                get
                {
                    return this.mDsEEnt;
                }
                set
                {
                    this.mDsEEnt = value;
                }
            }

            public string MotAnu
            {
                get
                {
                    return this.mMotAnu;
                }
                set
                {
                    this.mMotAnu = value;
                }
            }

            public string DsIUrd
            {
                get
                {
                    return this.mDsIUrd;
                }
                set
                {
                    this.mDsIUrd = value;
                }
            }

            public string NomSeA
            {
                get
                {
                    return this.mNomSeA;
                }
                set
                {
                    this.mNomSeA = value;
                }
            }

            public bool TieMre
            {
                get
                {
                    return this.mTieMre;
                }
                set
                {
                    this.mTieMre = value;
                }
            }

            public bool TieRre
            {
                get
                {
                    return this.mTieRre;
                }
                set
                {
                    this.mTieRre = value;
                }
            }

            public string MotRec
            {
                get
                {
                    return this.mMotRec;
                }
                set
                {
                    this.mMotRec = value;
                }
            }

            public string ResRec
            {
                get
                {
                    return this.mResRec;
                }
                set
                {
                    this.mResRec = value;
                }
            }

            public string AudEnt
            {
                get
                {
                    return this.mAudEnt;
                }
                set
                {
                    this.mAudEnt = value;
                }
            }

            public string AudCon
            {
                get
                {
                    return this.mAudCon;
                }
                set
                {
                    this.mAudCon = value;
                }
            }

            public string AudApr
            {
                get
                {
                    return this.mAudApr;
                }
                set
                {
                    this.mAudApr = value;
                }
            }

            public string AudRev
            {
                get
                {
                    return this.mAudRev;
                }
                set
                {
                    this.mAudRev = value;
                }
            }

            public string AudImp
            {
                get
                {
                    return this.mAudImp;
                }
                set
                {
                    this.mAudImp = value;
                }
            }

            public decimal VPreVta
            {
                get
                {
                    return this.mVPreVta;
                }
                set
                {
                    this.mVPreVta = value;
                }
            }

            public decimal VImpMo
            {
                get
                {
                    return this.mVImpMo;
                }
                set
                {
                    this.mVImpMo = value;
                }
            }

            public decimal VvtaMo
            {
                get
                {
                    return this.mVvtaMo;
                }
                set
                {
                    this.mVvtaMo = value;
                }
            }

            public decimal? Unidad
            {
                get
                {
                    return this.mUnidad;
                }
                set
                {
                    this.mUnidad = value;
                }
            }

            public int OrdSer
            {
                get
                {
                    return this.mOrdSer;
                }
                set
                {
                    this.mOrdSer = value;
                }
            }

            public int? CodSeg
            {
                get
                {
                    return this.mCodSeg;
                }
                set
                {
                    this.mCodSeg = value;
                }
            }

            public string HorEnt
            {
                get
                {
                    return this.mHorEnt;
                }
                set
                {
                    this.mHorEnt = value;
                }
            }

            public bool IndSel
            {
                get
                {
                    return this.mIndSel;
                }
                set
                {
                    this.mIndSel = value;
                }
            }

            public DateTime? FecEnt_Orden
            {
                get
                {
                    return this.mFecEnt_Orden;
                }
                set
                {
                    this.mFecEnt_Orden = value;
                }
            }

            public string NCoPac
            {
                get
                {
                    return this.mNCoPac;
                }
                set
                {
                    this.mNCoPac = value;
                }
            }

            public string NCoMed
            {
                get
                {
                    return this.mNCoMed;
                }
                set
                {
                    this.mNCoMed = value;
                }
            }

            public string NomSed
            {
                get
                {
                    return this.mNomSed;
                }
                set
                {
                    this.mNomSed = value;
                }
            }

            public string DesTCl
            {
                get
                {
                    return this.mDesTCl;
                }
                set
                {
                    this.mDesTCl = value;
                }
            }

            public DateTime FecAte
            {
                get
                {
                    return this.mFecAte;
                }
                set
                {
                    this.mFecAte = value;
                }
            }

            public int? CodEmS
            {
                get
                {
                    return this.mCodEmS;
                }
                set
                {
                    this.mCodEmS = value;
                }
            }

            public int? CodSeS
            {
                get
                {
                    return this.mCodSeS;
                }
                set
                {
                    this.mCodSeS = value;
                }
            }

            public int? CodTcS
            {
                get
                {
                    return this.mCodTcS;
                }
                set
                {
                    this.mCodTcS = value;
                }
            }

            public int? NumOrS
            {
                get
                {
                    return this.mNumOrS;
                }
                set
                {
                    this.mNumOrS = value;
                }
            }

            public int? NumSsS
            {
                get
                {
                    return this.mNumSsS;
                }
                set
                {
                    this.mNumSsS = value;
                }
            }

            public int CodSeP
            {
                get
                {
                    return this.mCodSeP;
                }
                set
                {
                    this.mCodSeP = value;
                }
            }

            public bool IndPaq
            {
                get
                {
                    return this.mIndPaq;
                }
                set
                {
                    this.mIndPaq = value;
                }
            }

            public int CanSer
            {
                get
                {
                    return this.mCanSer;
                }
                set
                {
                    this.mCanSer = value;
                }
            }

            public int? CodAre
            {
                get
                {
                    return this.mCodAre;
                }
                set
                {
                    this.mCodAre = value;
                }
            }

            public string NomAre
            {
                get
                {
                    return this.mNomAre;
                }
                set
                {
                    this.mNomAre = value;
                }
            }

            public string NomEsp
            {
                get
                {
                    return this.mNomEsp;
                }
                set
                {
                    this.mNomEsp = value;
                }
            }
        }

        public class Resultado
        {
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSse;
            private int mCodSer;
            private int mTipFor;
            private int mTipEst;
            private int mGruAna;
            private int mTipDet;
            private int mEstRes;
            private int? mCodCom;
            private int? mOrdCla;
            private int? mOrdCom;
            private int? mNumSco;
            private int? mCodAre;
            private int? mCodMue;
            private int? mCodRan;
            private int? mOrdRan;
            private int? mNumSST;
            private int? mJerDep;
            private string mNomSer;
            private string mNomCla;
            private string mNomCom;
            private string mOpeRes;
            private string mValFmt;
            private string mUniExp;
            private string mNomRan;
            private string mDesMet;
            private string mComEnt;
            private string mAudImp;
            private string mAudApr;
            private string mUsrApr;
            private string mNomAre;
            private string mNomMue;
            private string mCondic;
            private string mIdAten;
            private string mComRan;
            private string mNomPac;
            private bool mIndNor;
            private bool mAplCon;
            private bool mIndCri;
            private byte[] mValImg;

            public Resultado()
            {
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSse = 0;
                this.mCodSer = 0;
                this.mTipFor = 0;
                this.mTipEst = 0;
                this.mGruAna = 0;
                this.mTipDet = 0;
                this.mCodCom = new int?();
                this.mOrdCla = new int?();
                this.mOrdCom = new int?();
                this.mNomSer = "";
                this.mNomCla = "";
                this.mNomCom = "";
                this.mOpeRes = "";
                this.mValFmt = "";
                this.mUniExp = "";
                this.mNomRan = "";
                this.mDesMet = "";
                this.mComEnt = "";
                this.mAudImp = "";
                this.mAudApr = "";
                this.UsrApr = "";
                this.mNumSco = new int?();
                this.mCodAre = new int?();
                this.mCodMue = new int?();
                this.mNomAre = "";
                this.mNomMue = "";
                this.mIndNor = true;
                this.mIndCri = true;
                this.mCodRan = new int?();
                this.mCondic = "";
                this.mAplCon = true;
                this.mOrdRan = new int?();
                this.mEstRes = 0;
                this.mIdAten = "";
                this.mComRan = "";
                this.mNomPac = "";
                this.mNumSST = new int?();
                this.mJerDep = new int?();
                this.mValImg = (byte[])null;
            }

            public string IdAten
            {
                get
                {
                    return this.mIdAten;
                }
                set
                {
                    this.mIdAten = value;
                }
            }

            public byte[] ValImg
            {
                get
                {
                    return this.mValImg;
                }
                set
                {
                    this.mValImg = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSse
            {
                get
                {
                    return this.mNumSse;
                }
                set
                {
                    this.mNumSse = value;
                }
            }

            public int? NumSco
            {
                get
                {
                    return this.mNumSco;
                }
                set
                {
                    this.mNumSco = value;
                }
            }

            public int CodSer
            {
                get
                {
                    return this.mCodSer;
                }
                set
                {
                    this.mCodSer = value;
                }
            }

            public int TipFor
            {
                get
                {
                    return this.mTipFor;
                }
                set
                {
                    this.mTipFor = value;
                }
            }

            public int TipEst
            {
                get
                {
                    return this.mTipEst;
                }
                set
                {
                    this.mTipEst = value;
                }
            }

            public int GruAna
            {
                get
                {
                    return this.mGruAna;
                }
                set
                {
                    this.mGruAna = value;
                }
            }

            public int TipDet
            {
                get
                {
                    return this.mTipDet;
                }
                set
                {
                    this.mTipDet = value;
                }
            }

            public int? CodCom
            {
                get
                {
                    return this.mCodCom;
                }
                set
                {
                    this.mCodCom = value;
                }
            }

            public int? OrdCla
            {
                get
                {
                    return this.mOrdCla;
                }
                set
                {
                    this.mOrdCla = value;
                }
            }

            public int? OrdCom
            {
                get
                {
                    return this.mOrdCom;
                }
                set
                {
                    this.mOrdCom = value;
                }
            }

            public string NomSer
            {
                get
                {
                    return this.mNomSer;
                }
                set
                {
                    this.mNomSer = value;
                }
            }

            public string NomCla
            {
                get
                {
                    return this.mNomCla;
                }
                set
                {
                    this.mNomCla = value;
                }
            }

            public string NomCom
            {
                get
                {
                    return this.mNomCom;
                }
                set
                {
                    this.mNomCom = value;
                }
            }

            public string OpeRes
            {
                get
                {
                    return this.mOpeRes;
                }
                set
                {
                    this.mOpeRes = value;
                }
            }

            public string ValFmt
            {
                get
                {
                    return this.mValFmt;
                }
                set
                {
                    this.mValFmt = value;
                }
            }

            public string UniExp
            {
                get
                {
                    return this.mUniExp;
                }
                set
                {
                    this.mUniExp = value;
                }
            }

            public string NomRan
            {
                get
                {
                    return this.mNomRan;
                }
                set
                {
                    this.mNomRan = value;
                }
            }

            public string DesMet
            {
                get
                {
                    return this.mDesMet;
                }
                set
                {
                    this.mDesMet = value;
                }
            }

            public string ComEnt
            {
                get
                {
                    return this.mComEnt;
                }
                set
                {
                    this.mComEnt = value;
                }
            }

            public string AudImp
            {
                get
                {
                    return this.mAudImp;
                }
                set
                {
                    this.mAudImp = value;
                }
            }

            public string AudApr
            {
                get
                {
                    return this.mAudApr;
                }
                set
                {
                    this.mAudApr = value;
                }
            }

            public string UsrApr
            {
                get
                {
                    return this.mUsrApr;
                }
                set
                {
                    this.mUsrApr = value;
                }
            }

            public int? CodAre
            {
                get
                {
                    return this.mCodAre;
                }
                set
                {
                    this.mCodAre = value;
                }
            }

            public string NomAre
            {
                get
                {
                    return this.mNomAre;
                }
                set
                {
                    this.mNomAre = value;
                }
            }

            public int? CodMue
            {
                get
                {
                    return this.mCodMue;
                }
                set
                {
                    this.mCodMue = value;
                }
            }

            public string NomMue
            {
                get
                {
                    return this.mNomMue;
                }
                set
                {
                    this.mNomMue = value;
                }
            }

            public bool IndNor
            {
                get
                {
                    return this.mIndNor;
                }
                set
                {
                    this.mIndNor = value;
                }
            }

            public bool IndCri
            {
                get
                {
                    return this.mIndCri;
                }
                set
                {
                    this.mIndCri = value;
                }
            }

            public int? CodRan
            {
                get
                {
                    return this.mCodRan;
                }
                set
                {
                    this.mCodRan = value;
                }
            }

            public string Condic
            {
                get
                {
                    return this.mCondic;
                }
                set
                {
                    this.mCondic = value;
                }
            }

            public bool AplCon
            {
                get
                {
                    return this.mAplCon;
                }
                set
                {
                    this.mAplCon = value;
                }
            }

            public int? OrdRan
            {
                get
                {
                    return this.mOrdRan;
                }
                set
                {
                    this.mOrdRan = value;
                }
            }

            public int EstRes
            {
                get
                {
                    return this.mEstRes;
                }
                set
                {
                    this.mEstRes = value;
                }
            }

            public string ComRan
            {
                get
                {
                    return this.mComRan;
                }
                set
                {
                    this.mComRan = value;
                }
            }

            public string NomPac
            {
                get
                {
                    return this.mNomPac;
                }
                set
                {
                    this.mNomPac = value;
                }
            }

            public int? NumSST
            {
                get
                {
                    return this.mNumSST;
                }
                set
                {
                    this.mNumSST = value;
                }
            }

            public int? JerDep
            {
                get
                {
                    return this.mJerDep;
                }
                set
                {
                    this.mJerDep = value;
                }
            }
        }

        public class HojaTrabajo
        {
            private int mCodHoj;
            private int mCodCom;
            private int mOrdSec;
            private string mAbrevi;

            public HojaTrabajo()
            {
                this.mCodHoj = 0;
                this.mCodCom = 0;
                this.mOrdSec = 0;
                this.mAbrevi = "";
            }

            public int CodHoj
            {
                get
                {
                    return this.mCodHoj;
                }
                set
                {
                    this.mCodHoj = value;
                }
            }

            public int CodCom
            {
                get
                {
                    return this.mCodCom;
                }
                set
                {
                    this.mCodCom = value;
                }
            }

            public int OrdSec
            {
                get
                {
                    return this.mOrdSec;
                }
                set
                {
                    this.mOrdSec = value;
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
        }

        public class HojaDiariaxServicio
        {
            private int mCodHoj;
            private int mNumSec;
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSse;
            private int mOrdSec;
            private DateTime mFecHoj;
            private bool mIndExc;
            private bool mIndReg;
            private string mAudCre;
            private string mAudMod;
            private string mIndEli;

            public HojaDiariaxServicio()
            {
                this.mCodHoj = 0;
                this.NumSec = 0;
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSse = 0;
                this.mOrdSec = 0;
                this.IndExc = false;
                this.IndReg = true;
                this.mAudCre = "";
                this.mAudMod = "";
            }

            public int CodHoj
            {
                get
                {
                    return this.mCodHoj;
                }
                set
                {
                    this.mCodHoj = value;
                }
            }

            public int NumSec
            {
                get
                {
                    return this.mNumSec;
                }
                set
                {
                    this.mNumSec = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSse
            {
                get
                {
                    return this.mNumSse;
                }
                set
                {
                    this.mNumSse = value;
                }
            }

            public int OrdSec
            {
                get
                {
                    return this.mOrdSec;
                }
                set
                {
                    this.mOrdSec = value;
                }
            }

            public DateTime FecHoj
            {
                get
                {
                    return this.mFecHoj;
                }
                set
                {
                    this.mFecHoj = value;
                }
            }

            public bool IndExc
            {
                get
                {
                    return this.mIndExc;
                }
                set
                {
                    this.mIndExc = value;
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
        }

        public class ServiciosOrdendos
        {
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSse;
            private int mCodSer;
            private int mTipAte;
            private int mCodCli;
            private int mEdaPac;
            private int mEstRes;
            private int? mCodMed;
            private int? mCodPac;
            private int? mCodMue;
            private string mIdeExt;
            private string mSexPac;
            private string mNcoPac;
            private string mNcoMed;
            private string mNomSed;
            private string mNomCom;
            private string mDstAte;
            private string mDesTcl;
            private string mNomSer;
            private string mDseRes;
            private string mAudCon;
            private string mAudApr;
            private string mAudImp;
            private string mAudEnt;
            private string mAudRev;
            private string mMotRec;
            private string mResRec;
            private string mAudCre;
            private string mAudMod;
            private string mDsEent;
            private string mTipEda;
            private string mNomAre;
            private string mIdeEx2;
            private string mIdeEx3;
            private string mIdAten;
            private DateTime mFecAte;
            private DateTime? mFecEnt;
            private bool mIndUrg;
            private bool mIndReg;
            private bool mIndPro;
            private decimal mPreVta;
            private string mFyHSol;
            private string mFyHMTo;
            private string mFyHMRe;
            private string mFyHMVe;
            private string mFyHRIn;
            private string mFyHRAp;
            private string mFyHRIm;
            private string mFyHREn;
            private string mCodSeg;
            private string mNomMue;

            public ServiciosOrdendos()
            {
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSse = 0;
                this.mCodSer = 0;
                this.mTipAte = 0;
                this.mCodCli = 0;
                this.mEdaPac = 0;
                this.mEstRes = 0;
                this.mCodMed = new int?();
                this.mCodPac = new int?();
                this.mIdeExt = "";
                this.mSexPac = "";
                this.mNcoPac = "";
                this.mNcoMed = "";
                this.mNomSed = "";
                this.mNomCom = "";
                this.mDstAte = "";
                this.mDesTcl = "";
                this.mNomSer = "";
                this.mDseRes = "";
                this.mAudCon = "";
                this.mAudApr = "";
                this.mAudImp = "";
                this.mAudRev = "";
                this.mAudEnt = "";
                this.mMotRec = "";
                this.mResRec = "";
                this.mAudCre = "";
                this.mAudMod = "";
                this.mFecEnt = new DateTime?();
                this.mIndUrg = false;
                this.mIndReg = true;
                this.mPreVta = new decimal(0);
                this.mDsEent = "";
                this.mNomAre = "";
                this.mIndPro = false;
                this.mCodSeg = "";
            }

            public int? CodMue
            {
                get
                {
                    return this.mCodMue;
                }
                set
                {
                    this.mCodMue = value;
                }
            }

            public string NomMue
            {
                get
                {
                    return this.mNomMue;
                }
                set
                {
                    this.mNomMue = value;
                }
            }

            public string CodSeg
            {
                get
                {
                    return this.mCodSeg;
                }
                set
                {
                    this.mCodSeg = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSse
            {
                get
                {
                    return this.mNumSse;
                }
                set
                {
                    this.mNumSse = value;
                }
            }

            public int CodSer
            {
                get
                {
                    return this.mCodSer;
                }
                set
                {
                    this.mCodSer = value;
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

            public decimal PreVta
            {
                get
                {
                    return this.mPreVta;
                }
                set
                {
                    this.mPreVta = value;
                }
            }

            public int TipAte
            {
                get
                {
                    return this.mTipAte;
                }
                set
                {
                    this.mTipAte = value;
                }
            }

            public int CodCli
            {
                get
                {
                    return this.mCodCli;
                }
                set
                {
                    this.mCodCli = value;
                }
            }

            public int EdaPac
            {
                get
                {
                    return this.mEdaPac;
                }
                set
                {
                    this.mEdaPac = value;
                }
            }

            public string TipEda
            {
                get
                {
                    return this.mTipEda;
                }
                set
                {
                    this.mTipEda = value;
                }
            }

            public int EstRes
            {
                get
                {
                    return this.mEstRes;
                }
                set
                {
                    this.mEstRes = value;
                }
            }

            public int? CodPac
            {
                get
                {
                    return this.mCodPac;
                }
                set
                {
                    this.mCodPac = value;
                }
            }

            public int? CodMed
            {
                get
                {
                    return this.mCodMed;
                }
                set
                {
                    this.mCodMed = value;
                }
            }

            public DateTime FecAte
            {
                get
                {
                    return this.mFecAte;
                }
                set
                {
                    this.mFecAte = value;
                }
            }

            public DateTime? FecEnt
            {
                get
                {
                    return this.mFecEnt;
                }
                set
                {
                    this.mFecEnt = value;
                }
            }

            public string IdeExt
            {
                get
                {
                    return this.mIdeExt;
                }
                set
                {
                    this.mIdeExt = value;
                }
            }

            public string SexPac
            {
                get
                {
                    return this.mSexPac;
                }
                set
                {
                    this.mSexPac = value;
                }
            }

            public string NcoPac
            {
                get
                {
                    return this.mNcoPac;
                }
                set
                {
                    this.mNcoPac = value;
                }
            }

            public string NcoMed
            {
                get
                {
                    return this.mNcoMed;
                }
                set
                {
                    this.mNcoMed = value;
                }
            }

            public string NomSed
            {
                get
                {
                    return this.mNomSed;
                }
                set
                {
                    this.mNomSed = value;
                }
            }

            public string NomCom
            {
                get
                {
                    return this.mNomCom;
                }
                set
                {
                    this.mNomCom = value;
                }
            }

            public string DstAte
            {
                get
                {
                    return this.mDstAte;
                }
                set
                {
                    this.mDstAte = value;
                }
            }

            public string DesTcl
            {
                get
                {
                    return this.mDesTcl;
                }
                set
                {
                    this.mDesTcl = value;
                }
            }

            public string NomSer
            {
                get
                {
                    return this.mNomSer;
                }
                set
                {
                    this.mNomSer = value;
                }
            }

            public string NomAre
            {
                get
                {
                    return this.mNomAre;
                }
                set
                {
                    this.mNomAre = value;
                }
            }

            public string DseRes
            {
                get
                {
                    return this.mDseRes;
                }
                set
                {
                    this.mDseRes = value;
                }
            }

            public string AudCon
            {
                get
                {
                    return this.mAudCon;
                }
                set
                {
                    this.mAudCon = value;
                }
            }

            public string AudApr
            {
                get
                {
                    return this.mAudApr;
                }
                set
                {
                    this.mAudApr = value;
                }
            }

            public string AudImp
            {
                get
                {
                    return this.mAudImp;
                }
                set
                {
                    this.mAudImp = value;
                }
            }

            public string AudEnt
            {
                get
                {
                    return this.mAudEnt;
                }
                set
                {
                    this.mAudEnt = value;
                }
            }

            public string AudRev
            {
                get
                {
                    return this.mAudRev;
                }
                set
                {
                    this.mAudRev = value;
                }
            }

            public string MotRec
            {
                get
                {
                    return this.mMotRec;
                }
                set
                {
                    this.mMotRec = value;
                }
            }

            public string ResRec
            {
                get
                {
                    return this.mResRec;
                }
                set
                {
                    this.mResRec = value;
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

            public bool IndUrg
            {
                get
                {
                    return this.mIndUrg;
                }
                set
                {
                    this.mIndUrg = value;
                }
            }

            public string DsEent
            {
                get
                {
                    return this.mDsEent;
                }
                set
                {
                    this.mDsEent = value;
                }
            }

            public bool IndPro
            {
                get
                {
                    return this.mIndPro;
                }
                set
                {
                    this.mIndPro = value;
                }
            }

            public string IdeEx2
            {
                get
                {
                    return this.mIdeEx2;
                }
                set
                {
                    this.mIdeEx2 = value;
                }
            }

            public string IdeEx3
            {
                get
                {
                    return this.mIdeEx3;
                }
                set
                {
                    this.mIdeEx3 = value;
                }
            }

            public string IdAten
            {
                get
                {
                    return this.mIdAten;
                }
                set
                {
                    this.mIdAten = value;
                }
            }

            public string FyHSol
            {
                get
                {
                    return this.mFyHSol;
                }
                set
                {
                    this.mFyHSol = value;
                }
            }

            public string FyHMTo
            {
                get
                {
                    return this.mFyHMTo;
                }
                set
                {
                    this.mFyHMTo = value;
                }
            }

            public string FyHMRe
            {
                get
                {
                    return this.mFyHMRe;
                }
                set
                {
                    this.mFyHMRe = value;
                }
            }

            public string FyHMVe
            {
                get
                {
                    return this.mFyHMVe;
                }
                set
                {
                    this.mFyHMVe = value;
                }
            }

            public string FyHRIn
            {
                get
                {
                    return this.mFyHRIn;
                }
                set
                {
                    this.mFyHRIn = value;
                }
            }

            public string FyHRAp
            {
                get
                {
                    return this.mFyHRAp;
                }
                set
                {
                    this.mFyHRAp = value;
                }
            }

            public string FyHRIm
            {
                get
                {
                    return this.mFyHRIm;
                }
                set
                {
                    this.mFyHRIm = value;
                }
            }

            public string FyHREn
            {
                get
                {
                    return this.mFyHREn;
                }
                set
                {
                    this.mFyHREn = value;
                }
            }
        }

        public class OrdenMuestraxServicio
        {
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSMu;
            private int mNumSse;
            private bool mIndReg;
            private string mAudCre;
            private string mAudMod;
            private string mIndEli;

            public OrdenMuestraxServicio()
            {
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSMu = 0;
                this.mNumSse = 0;
                this.mIndReg = false;
                this.mAudCre = string.Empty;
                this.mAudMod = string.Empty;
                this.mIndEli = string.Empty;
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTCl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSMu
            {
                get
                {
                    return this.mNumSMu;
                }
                set
                {
                    this.mNumSMu = value;
                }
            }

            public int NumSse
            {
                get
                {
                    return this.mNumSse;
                }
                set
                {
                    this.mNumSse = value;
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
        }

        public class OrdenxVariable
        {
            private int mCodEmp;
            private int mCodSed;
            private int mCodTcl;
            private int mNumOrd;
            private int mNumSSe;
            private int mNumSVa;
            private int mCodVar;
            private int mLonDat;
            private int mCamFij;
            private int mOrdCam;
            private int? mCodVav;
            private string mNomVar;
            private string mValVar;
            private string mAudCre;
            private string mAudMod;
            private string mIndEli;
            private string mTipDat;
            private string mModIng;
            private string mForDat;
            private string mNomSec;
            private bool mIndReg;
            private byte[] mValImg;

            public OrdenxVariable()
            {
                this.mCodEmp = 0;
                this.mCodSed = 0;
                this.mCodTcl = 0;
                this.mNumOrd = 0;
                this.mNumSSe = 0;
                this.mNumSVa = 0;
                this.mCodVar = 0;
                this.mNomVar = string.Empty;
                this.mValVar = string.Empty;
                this.mCodVav = new int?();
                this.mIndReg = false;
                this.mAudCre = string.Empty;
                this.mAudMod = string.Empty;
                this.mIndEli = string.Empty;
                this.mLonDat = 0;
                this.mCamFij = 0;
                this.mOrdCam = 0;
                this.mTipDat = string.Empty;
                this.mModIng = string.Empty;
                this.mForDat = string.Empty;
                this.mNomSec = string.Empty;
                this.mValImg = (byte[])null;
            }

            public byte[] ValImg
            {
                get
                {
                    return this.mValImg;
                }
                set
                {
                    this.mValImg = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTcl
            {
                get
                {
                    return this.mCodTcl;
                }
                set
                {
                    this.mCodTcl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public int NumSSe
            {
                get
                {
                    return this.mNumSSe;
                }
                set
                {
                    this.mNumSSe = value;
                }
            }

            public int NumSVa
            {
                get
                {
                    return this.mNumSVa;
                }
                set
                {
                    this.mNumSVa = value;
                }
            }

            public int CodVar
            {
                get
                {
                    return this.mCodVar;
                }
                set
                {
                    this.mCodVar = value;
                }
            }

            public string NomVar
            {
                get
                {
                    return this.mNomVar;
                }
                set
                {
                    this.mNomVar = value;
                }
            }

            public string NomSec
            {
                get
                {
                    return this.mNomSec;
                }
                set
                {
                    this.mNomSec = value;
                }
            }

            public string ValVar
            {
                get
                {
                    return this.mValVar;
                }
                set
                {
                    this.mValVar = value;
                }
            }

            public int? CodVav
            {
                get
                {
                    return this.mCodVav;
                }
                set
                {
                    this.mCodVav = value;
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

            public string TipDat
            {
                get
                {
                    return this.mTipDat;
                }
                set
                {
                    this.mTipDat = value;
                }
            }

            public string ModIng
            {
                get
                {
                    return this.mModIng;
                }
                set
                {
                    this.mModIng = value;
                }
            }

            public int LonDat
            {
                get
                {
                    return this.mLonDat;
                }
                set
                {
                    this.mLonDat = value;
                }
            }

            public string ForDat
            {
                get
                {
                    return this.mForDat;
                }
                set
                {
                    this.mForDat = value;
                }
            }

            public int CamFij
            {
                get
                {
                    return this.mCamFij;
                }
                set
                {
                    this.mCamFij = value;
                }
            }

            public int OrdCam
            {
                get
                {
                    return this.mOrdCam;
                }
                set
                {
                    this.mOrdCam = value;
                }
            }
        }

        public class OrdenImg
        {
            public int CodOxI { get; set; }

            public int CodEmp { get; set; }

            public int CodSed { get; set; }

            public int CodTCl { get; set; }

            public int NumOrd { get; set; }

            public byte[] ImgFot { get; set; }

            public byte[] ImgHue { get; set; }

            public byte[] ImgFir { get; set; }

            public bool IndReg { get; set; }

            public string AudCre { get; set; }

            public string AudMod { get; set; }
        }

        public class ImpresionResultado
        {
            public int mCodImR;
            public int mCODUSR;
            public int mCodEmp;
            public int mCodSed;
            public int mCodTCl;
            public int mNumOrd;
            private DateTime mFecImp;

            public int CodImR
            {
                get
                {
                    return this.mCodImR;
                }
                set
                {
                    this.mCodImR = value;
                }
            }

            public int CODUSR
            {
                get
                {
                    return this.mCODUSR;
                }
                set
                {
                    this.mCODUSR = value;
                }
            }

            public int CodEmp
            {
                get
                {
                    return this.mCodEmp;
                }
                set
                {
                    this.mCodEmp = value;
                }
            }

            public int CodSed
            {
                get
                {
                    return this.mCodSed;
                }
                set
                {
                    this.mCodSed = value;
                }
            }

            public int CodTCl
            {
                get
                {
                    return this.mCodTCl;
                }
                set
                {
                    this.mCodTCl = value;
                }
            }

            public int NumOrd
            {
                get
                {
                    return this.mNumOrd;
                }
                set
                {
                    this.mNumOrd = value;
                }
            }

            public DateTime FecImp
            {
                get
                {
                    return this.mFecImp;
                }
                set
                {
                    this.mFecImp = value;
                }
            }
        }

        public class OrdenxServicioOrdenxComponente
        {
            public string NomFMe { get; set; }

            public int NumSSe { get; set; }

            public bool Select { get; set; }

            public bool ProExt { get; set; }

            public int CodEmp { get; set; }

            public int? TieEnt { get; set; }

            public int CodSed { get; set; }

            public int CodTcl { get; set; }

            public int NumOrd { get; set; }

            public int CodEsp { get; set; }

            public int NumSeeF { get; set; }

            public int CodSer { get; set; }

            public int EstRes { get; set; }

            public int? EstEnt { get; set; }

            public bool IndUrd { get; set; }

            public bool TieCom { get; set; }

            public bool IndReg { get; set; }

            public DateTime? FecEnt { get; set; }

            public string AudCre { get; set; }

            public string AudMod { get; set; }

            public string ComEnt { get; set; }

            public string IndEli { get; set; }

            public int? CodTse { get; set; }

            public string NomSer { get; set; }

            public string CodSEx { get; set; }

            public bool IndModOrdenxServicio { get; set; }

            public bool IndModOrdenxServicioComentario { get; set; }

            public string DsERes { get; set; }

            public string DsEEnt { get; set; }

            public string MotAnu { get; set; }

            public string DsIUrd { get; set; }

            public string NomSeA { get; set; }

            public bool TieMre { get; set; }

            public bool TieRre { get; set; }

            public string MotRec { get; set; }

            public string ResRec { get; set; }

            public string AudEnt { get; set; }

            public string AudCon { get; set; }

            public string AudApr { get; set; }

            public string AudRev { get; set; }

            public string AudImp { get; set; }

            public decimal VPreVta { get; set; }

            public decimal VImpMo { get; set; }

            public decimal VvtaMo { get; set; }

            public decimal? Unidad { get; set; }

            public int OrdSer { get; set; }

            public int? CodSeg { get; set; }

            public string HorEnt { get; set; }

            public bool IndSel { get; set; }

            public DateTime? FecEnt_Orden { get; set; }

            public string NCoPac { get; set; }

            public string NCoMed { get; set; }

            public string NomSed { get; set; }

            public string DesTCl { get; set; }

            public DateTime FecAte { get; set; }

            public int? CodEmS { get; set; }

            public int? CodSeS { get; set; }

            public int? CodTcS { get; set; }

            public int? NumOrS { get; set; }

            public int? NumSsS { get; set; }

            public int CodSeP { get; set; }

            public bool IndPaq { get; set; }

            public int CanSer { get; set; }

            public int? CodAre { get; set; }

            public string NomAre { get; set; }

            public string NomEsp { get; set; }

            public byte[] ValImg { get; set; }

            public byte[] ValImg_A { get; set; }

            public int NumSco { get; set; }

            public int NumSse { get; set; }

            public int CodCom { get; set; }

            public string OpeRes { get; set; }

            public string CodCEx { get; set; }

            public string OpeRes_A { get; set; }

            public string ValRes { get; set; }

            public string ValRes_A { get; set; }

            public string ValFmt { get; set; }

            public string RefNor { get; set; }

            public bool IndNor { get; set; }

            public bool IndCri { get; set; }

            public string NomCom { get; set; }

            public int? ModIng { get; set; }

            public int TipDat { get; set; }

            public string UniExp { get; set; }

            public string ForDat { get; set; }

            public bool ConIng { get; set; }

            public bool Aleano { get; set; }

            public bool IndModOrdenxComponente { get; set; }

            public string Abrevi { get; set; }

            public string ForMul { get; set; }

            public string ValIng { get; set; }

            public int? CodVal { get; set; }

            public bool IndExc { get; set; }

            public int CanRep { get; set; }

            public bool IndTra { get; set; }

            public int? OriRes { get; set; }

            public int? IdEqui { get; set; }

            public string IdTest { get; set; }

            public int NivDet { get; set; }

            public bool Desplegado { get; set; }

            public bool Aprob { get; set; }

            public int CanCom { get; set; }
        }
    }
}
