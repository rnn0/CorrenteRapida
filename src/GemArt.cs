using System;
using System.Collections.Generic;

using V3 = System.Numerics.Vector3;

namespace CorrenteRapida;

/// <summary>Uma camada a desenhar. Unidades = tamanho interno do botão; (0,0) = centro, y para cima.</summary>
internal struct Spr
{
    public int Tex;
    public float X, Y, W, H, Rot, A;
    public Spr(int tex, float x, float y, float w, float h, float rot, float a)
    { Tex = tex; X = x; Y = y; W = w; H = h; Rot = rot; A = a < 0f ? 0f : a > 1f ? 1f : a; }
}

/// <summary>Texturas (RGBA float, linhas de baixo para cima) e animação de um elemento.</summary>
internal sealed partial class GemStyle
{
    public readonly List<float[]> Tex = new();
    public readonly List<int> Size = new();
    public int Ball, Hole, Shadow, Gem;
    public readonly int Kind;
    public GemStyle(int kind) { Kind = kind; }

    public int Add(int size, float[] px) { Tex.Add(px); Size.Add(size); return Tex.Count - 1; }
    /// <summary>Solta as texturas em float depois que o atlas foi montado (os índices continuam valendo).</summary>
    public void FreePixels() { for (int i = 0; i < Tex.Count; i++) Tex[i] = Array.Empty<float>(); }

    // Índices das texturas de aura (preenchidos por GemArt.Build).
    public int Halo = -1, A1 = -1, A2 = -1, A3 = -1, A4 = -1, Particle = -1;

    // Evolução por tempo de uso.
    public int Gem2, RingBronze, RingSilver, RingGold, GemGlow, Shard, Progress;
    public int M1 = -1, M2 = -1, M3 = -1, M4 = -1, M5 = -1, M6 = -1, M7 = -1;   // motivos do nível Lendário
    internal static int LuzMode = 6;   // 1 prisma, 2 mandala, 3 esferas, 4 coroa solar, 5 rosácea, 6 fusão (coroa + mandala + esferas)
    internal static int MegaraMode = 2;
    internal static int StormLegend = 6;   // Tempestade Lendária 3D: 6 estrelas binárias (as outras opções eram do raio de citrino e não são mais geradas)
    internal static int GeloMode = 6;   // 5 runa vampírica, 6 vampiro dormindo no bloco de gelo   // 0 estrela congela/quebra, 1 coração congelado, 3 tempestade de inverno, 4 prisão de gelo   // 1 ouroboros, 2 tendrils de simbionte
    public int Cracks, EnergyA, EnergyB; // rachaduras e energia no buraco da joia
    public int Veins = -1;               // veios brilhando na superfície da bola
    public int InnerA = -1, InnerB = -1;  // poder obscuro girando dentro da bola (Sangue)
    public int LinkFace = -1, LinkEdge = -1, Collar = -1;   // correntes e gola de vampiro (Sangue)
    public int[] BatFrames = Array.Empty<int>();             // morcego batendo as asas (3 quadros)
    public int[] Liquid = Array.Empty<int>();                // sangue líquido dentro da gota (inclinações da superfície)
    public int GlassTop = -1, HotFace = -1, HotEdge = -1, Spark = -1, VeinA = -1, VeinB = -1, Eyes = -1;
    public int Sclera = -1, Iris = -1, Pupil = -1, MiniEye = -1, Venom = -1;  // olho vivo da Corrompida
    public int[] Lids = Array.Empty<int>();
    public int[] EyeFrames = Array.Empty<int>();             // 3D: globo ocular renderizado [pupila][olhar x][olhar y]
    internal const int EyeNX = 9, EyeNY = 3;                  // pálpebras de escamas (0 = aberta .. fechada)
    public int IceSpike = -1, SnowDot = -1, Flake = -1, FrostCoat = -1, IceGlowA = -1, IceGlowB = -1,
               IceShell = -1, Mist = -1, FrostRing = -1, Glacier = -1, AuroraA = -1, AuroraB = -1;   // Gelo
    public int VampSharp = -1, JawTop = -1, JawBottom = -1;
    public int SkullJaw = -1, SkullHorns = -1, Shock = -1, Smoke = -1, Mane = -1, WingL = -1, WingR = -1, Feather = -1;
    public int[] EyeFlames = Array.Empty<int>();
    public int[] Filaments = Array.Empty<int>(), BoltVeins = Array.Empty<int>();
    public int PlasmaCore = -1;
    public int BoltCore = -1, CoilBand = -1, CoilGlow = -1, Tesla = -1, ERing = -1;
    public int[] EdgeSparks = Array.Empty<int>(), Lightning = Array.Empty<int>(), CoilRings = Array.Empty<int>();

    /// <summary>Tempestade: carga elétrica acumulando (0..1) e descarga (strike 0..1, -1 = nenhuma).</summary>
    static (float charge, float strike, int cyc) Storm(float t, float e)
    {
        float u = t / 2.4f; int cyc = (int)MathF.Floor(u); u -= cyc;
        float c = u < 0.84f ? MathF.Pow(u / 0.84f, 1.6f) : 1f - (u - 0.84f) / 0.16f;
        float st = u >= 0.84f ? (u - 0.84f) / 0.16f : -1f;
        return (c * e, e > 0.05f ? st : -1f, cyc);
    }
    public int[] GemFrames = Array.Empty<int>();
    public bool OpaqueBall;
    public int[] BallFrames = Array.Empty<int>(), EyeGoo = Array.Empty<int>(), BallGlow = Array.Empty<int>();
    public int[] GooStrand = Array.Empty<int>();             // 3D: fio de gosma afinando (0 grosso .. fino)
    public int GooDrip = -1, Rivulet = -1, RingGoo = -1, VampInner = -1; public int[] CBat = Array.Empty<int>(), CBatBend = Array.Empty<int>(), CBatGlowA = Array.Empty<int>(), CBatGlowB = Array.Empty<int>(); public float[][] CBatPts = Array.Empty<float[]>(); public int Wisp = -1;
    public int GooBlob = -1;
    public float KillAge = 99f;
    public int VbRing = -1, VbRays = -1, VbCore = -1;   // explosão de abate de V Blood
    public int KillCap = -1, KillStreak = -1, KillStreak2 = -1, LightFeather = -1, HaloRingTex = -1; public int[] HolyFire = Array.Empty<int>(), FireBack = Array.Empty<int>(), FireFront = Array.Empty<int>(), Veil = Array.Empty<int>(); public int FireBloom = -1, FireShard = -1, FireRim = -1; public int[] LightBat = Array.Empty<int>(); public bool KillGrab; public int KillGrabHi = -1; public int[] HolyFlame = Array.Empty<int>(), KillRunes = Array.Empty<int>();   // segundos desde que a joia absorveu um abate (definido pela barra)
    public int BloodVeins = -1, BloodRing = -1, LuzBeam = -1, HaloGem = -1;
    public int GlobeShell = -1, Tesla3D = -1, Pillar3D = -1, Cloud3D = -1, CloudFlash = -1, OrbitCrystal = -1; public int[] PillarRunes = Array.Empty<int>(), WingL3 = Array.Empty<int>(), WingR3 = Array.Empty<int>();
    public int GlobeShellUnused = -1; public int[] StormCrack = Array.Empty<int>();
    public int[] Icicle = Array.Empty<int>(), IceShard = Array.Empty<int>(); public int IceDrop = -1;
    readonly float[] _prevT = new float[8], _prevE = new float[8], _burstAt = { -99f, -99f, -99f, -99f, -99f, -99f, -99f, -99f };
    public int[] IceCrack = Array.Empty<int>(); public int IceCore = -1, IceDormant = -1; public float[] IceHit = Array.Empty<float>();   // 3D Gelo: energia e trincas acesas na pedra de gelo
    internal const int EnEvents = 8, IceHits = 8;   //  (brilho: 12 abertos + 4 deitados): morcego de cristal, de asas fechadas (0) a abertas
    public int[] TentFrames = Array.Empty<int>();   // [tentáculo*8 + quadro]: ondas de gosma correndo
    public int[] GooLid = Array.Empty<int>();   // membrana de gosma abrindo sobre o encaixe
                                     // 3D: pedaço de fio arrebentado pendurado            // 3D: bola animada (gosma escorrendo)
    public float CollarScale = 1f;
    public int[] RayFrames = Array.Empty<int>();
    public int[] CoreFrames = Array.Empty<int>();   // núcleo de energia animado (estrela de luz, núcleo da tempestade)
    public int[] GemCoreFrames = Array.Empty<int>(), SatFrames = Array.Empty<int>();
    public int KillBeamTex = -1;   // feixe de energia do abate da Tempestade
    public int RibbonTex = -1, LensTex = -1;   // abate do Caos: fita espaguetificada e onda de lente   // joia de energia desenhada por cima de tudo no centro (raio da Tempestade)
    public bool EnergyOrb;                          // a pedra é uma esfera de energia (Luz, Tempestade, Caos): sem encaixe, sem joia rígida
    public int ChainAnchor = -1, ShadowDot = -1, Socket = -1, SocketPoolTex = -1;
    public int[] LinkVariants = Array.Empty<int>();   // elos de lado com torções diferentes                   // olhal 3D onde a corrente se prende                        // bola de pedra/metal: sem efeitos "dentro" dela   // estilo 3D: quadros da pedra lapidada girando
    public int Rift = -1, ChaosCircle = -1, LinkRune = -1;
    int _lv;                       // nível do quadro atual (para as peças que evoluem)
    float _esc;                    // quanto a bola rúnica escapou neste quadro
    public int OrbSwirlA = -1, OrbSwirlB = -1, OrbRune = -1, MLinkFace = -1, MLinkEdge = -1, Plasma = -1;
    public Func<float, float, float> ChaosStarSd;
    public int SpikeTex = -1, ChaosCrackNet = -1, ChainPulse = -1, HoleTex = -1; public int[] ArcTex = Array.Empty<int>(), DiskBack = Array.Empty<int>();
    public float[] SpikeDir = Array.Empty<float>();   // por ponta: dx, dy, dz, comprimento, largura
    public int[] OrbShell = Array.Empty<int>(), StarFrames = Array.Empty<int>(); public int StarCore = -1;   // 3D Caos: casca de cristal lapidada girando por cima da energia
    public int[] OrbGlyphs = Array.Empty<int>();
    public int FlameInA = -1, FlameInB = -1, ChaosEyes = -1, GarEyes = -1, MouthIn = -1, FireBreath = -1;

    /// <summary>
    /// Bola rúnica presa por correntes de magia: tensão, uma corrente arrebenta e a bola escapa um pouco,
    /// a corrente dispara de volta, gruda e puxa a bola para o lugar.
    /// </summary>
    static (float tension, float escape, int broken, float reattach, float flash) OrbFight(float t, float e)
    {
        if (e < 0.05f) return (0f, 0f, -1, 0f, 0f);
        float u = t / 3.0f; int cyc = (int)MathF.Floor(u); u -= cyc;
        int b = ((cyc % 3) + 3) % 3;
        if (u < 0.45f) return (u / 0.45f * e, 0f, -1, 0f, 0f);
        if (u < 0.75f) { float q = (u - 0.45f) / 0.30f; return (0.3f * e, MathF.Sin(q * MathF.PI / 2f) * e, b, 0f, u < 0.50f ? 1f - (u - 0.45f) / 0.05f : 0f); }
        if (u < 0.85f) { float r = (u - 0.75f) / 0.10f; return (0.5f * e, e, b, r, r > 0.85f ? (r - 0.85f) / 0.15f : 0f); }
        float p = (u - 0.85f) / 0.15f;
        float back = 1f - p; back = back * back - 0.15f * MathF.Sin(p * MathF.PI);   // volta com um tranco
        return (0.6f * (1f - p) * e, back * e, -1, 0f, p < 0.3f ? 1f - p / 0.3f : 0f);
    }

    /// <summary>Combustão do Caos: carga 0..1 crescendo e explosão (burst 0..1, -1 = nenhuma).</summary>
    static (float charge, float burst, int cyc) Combust(float t, float e)
    {
        float u = t / 2.6f; int cyc = (int)MathF.Floor(u); u -= cyc;
        float c = u < 0.82f ? Sq(u / 0.82f) : 1f - (u - 0.82f) / 0.18f;
        float b = u >= 0.82f ? (u - 0.82f) / 0.18f : -1f;
        return (c * e, e > 0.05f ? b : -1f, cyc);
    }
    public int Armor = -1, StormA = -1, StormB = -1, Wind = -1, Blade = -1, Block = -1, BlockFrost = -1, Cube = -1;
    public int[] Glyphs = Array.Empty<int>(); public int RuneCircle = -1;
    public int[] LakeCracks = Array.Empty<int>(), BlockCracks = Array.Empty<int>(), Tornado = Array.Empty<int>();
    internal const float LiquidStep = 7.5f;
    static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

    /// <summary>Meia-largura máxima (em unidades da joia) ativa na Lendária e encaixada, medida percorrendo a animação.</summary>
    public float ExtActive, ExtIdle;

    internal void MeasureExtents()
    {
        var l = new List<Spr>();
        float Ext(float e)
        {
            float m = 0.5f;
            for (int f = 0; f < 120; f++)
            {
                Frame(e, 10f + f * 0.05f, Lendaria, 0f, l);
                foreach (var sp in l)
                {
                    if (sp.A < 0.08f) continue;
                    float r = sp.Rot * MathF.PI / 180f;
                    float hw = MathF.Abs(sp.W) * 0.5f * MathF.Abs(MathF.Cos(r)) + MathF.Abs(sp.H) * 0.5f * MathF.Abs(MathF.Sin(r));
                    m = MathF.Max(m, MathF.Abs(sp.X) + hw);
                }
            }
            return m;
        }
        ExtActive = Ext(1f);
        ExtIdle = Ext(0f);
        ResetCosmicClock();   // a medição avançou o relógio das joias novas; recomeça do zero
    }

    /// <summary>
    /// Ciclo do gelo: cristais crescem e congelam a estrela, estalam e explodem, e voltam a crescer.
    /// grow 0..1 (tamanho dos cristais), crack 0..1 (tremor/estalo), burst 0..1 (estilhaços voando, -1 = nenhum).
    /// </summary>
    static (float grow, float crack, float burst, int cyc) IceCycle(float t, float e)
    {
        float u = t / 2.8f; int cyc = (int)MathF.Floor(u); u -= cyc;
        float g, cr = 0f, b = -1f;
        if (u < 0.70f) { float q = u / 0.70f; g = q * q * (3f - 2f * q); }
        else if (u < 0.78f) { g = 1f; cr = (u - 0.70f) / 0.08f; }
        else { g = 0f; b = (u - 0.78f) / 0.22f; }
        return (0.22f * (1f - e) + g * e, cr * e, e > 0.05f ? b : -1f, cyc);
    }                           // graus entre quadros do líquido

    /// <summary>Batimento de coração (tum-tum): 0..1. Acelera quando a joia está ativa.</summary>
    static float Beat(float t, float bpm)
    {
        float p = t * bpm / 60f; p -= MathF.Floor(p);
        return MathF.Exp(-Sq((p - 0.04f) / 0.045f)) + 0.65f * MathF.Exp(-Sq((p - 0.22f) / 0.05f));
    }
    /// <summary>Respiração lenta (0..1), mais rápida com a joia ativa.</summary>
    static float Breath(float t, float e)
    {
        float a = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau / 4.2f), b = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau / 2.4f);
        return a * (1f - e) + b * e;
    }
    /// <summary>Coração congelado do vampiro: batida bem lenta (hibernação), acelera ao acordar.</summary>
    static float FrozenHeart(float t, float e) => Beat(t, 34f) * (1f - e) + Beat(t, 74f) * e;
    static float Heart(float t, float e) => Beat(t, 58f) * (1f - e) + Beat(t, 108f) * e;
    public int[] Shine = Array.Empty<int>(); // brilho atravessando a joia (quadros)
    public int Glint = -1;                   // cintilação nas pontas
    public float[] TipX = Array.Empty<float>(), TipY = Array.Empty<float>(); // pontas da joia (coords da textura)
    public bool AlwaysAnimate => Shine.Length > 0 || Cosmic || EnergyOrb;   // as esferas de energia nunca ficam paradas

    public const int Bruta = 0, Lapidada = 1, Bronzea = 2, Prateada = 3, Dourada = 4, Lustrosa = 5, Radiante = 6, Lendaria = 7;

    /// <summary>
    /// Monta as camadas do quadro. e = 0 encaixada .. 1 solta/ativa; t = segundos;
    /// level = nível de evolução; flash = 1..0 logo depois de subir de nível.
    /// </summary>
    /// <summary>Escala da joia inteira na barra (para as esferas ficarem do mesmo tamanho entre si).</summary>
    public float Scale = 1f;

    public void Frame(float e, float t, int level, float flash, List<Spr> o)
    {
        FrameCore(e, t, level, flash, o);
        if (Scale == 1f) return;
        for (int i = 0; i < o.Count; i++) { var sp = o[i]; sp.X *= Scale; sp.Y *= Scale; sp.W *= Scale; sp.H *= Scale; o[i] = sp; }
    }

    void FrameCore(float e, float t, int level, float flash, List<Spr> o)
    {
        o.Clear();
        _lv = level;
        if (Cosmic) { CosmicFrame(e, t, level, flash, o); return; }
        float lift = (EnergyOrb ? 0f : 0.30f) * e, s = 1f + 0.06f * e;   // a estrela de luz não sai do sol
        float gx = 0f, gy = lift;            // centro da joia
        float gemRot = 0f, strain = 0f;
        if (Kind == GemArt.Sangue && e > 0.001f)
        {
            // A gota tenta fugir: puxa para cima, treme e se debate; as correntes a seguram.
            float pull = 0.85f + 0.15f * MathF.Sin(t * 6.1f) + 0.06f * MathF.Max(0f, MathF.Sin(t * 2.3f));
            gx = e * (0.035f * MathF.Sin(t * 23f) + 0.022f * MathF.Sin(t * 37f + 1f));
            gy = lift * pull + e * 0.025f * MathF.Sin(t * 29f);
            gemRot = e * (7f * MathF.Sin(t * 19f) + 4f * MathF.Sin(t * 31f + 2f));
            strain = e * Math.Clamp((pull - 0.88f) / 0.12f, 0f, 1f);
        }
        if (Kind == GemArt.Caos)
        {
            // Investida: a caveira avança (cresce) no instante da explosão.
            var (_, bu, _) = Combust(t, e);
            if (bu >= 0f) s *= 1f + 0.10f * Sq(1f - bu);
        }
        float beat = Kind == GemArt.Sangue ? Heart(t, e) : 0f;
        if (Kind == GemArt.Caos) beat = Combust(t, e).charge;
        if (Kind == GemArt.Tempestade)
        {
            var (sc, ss, _) = Storm(t, e);
            beat = Math.Min(1f, 0.4f * sc + (ss >= 0f ? 1f - ss : 0f));
            gx += sc * sc * 0.02f * MathF.Sin(t * 47f);                       // o raio treme carregando
        }
        float breath = Kind == GemArt.Corrompida ? Breath(t, e) : 0f;
        if (Kind == GemArt.Corrompida) beat = breath;       // a respiração faz o papel do batimento
        if (Kind == GemArt.Gelo && GeloMode == 6) beat = CBat.Length > 0 ? WingBeat(t, e) : FrozenHeart(t, e);
        _esc = 0f;
        var fight = Kind == GemArt.Caos && OrbRune >= 0 && !EnergyOrb ? OrbFight(t, e) : (0f, 0f, -1, 0f, 0f);
        if (Kind == GemArt.Caos && OrbRune >= 0 && !EnergyOrb && e > 0.001f)
        {
            float ten = fight.Item1, esc = fight.Item2;
            int bk = fight.Item3 >= 0 ? fight.Item3 : 0;
            float side = bk == 0 ? 0.6f : bk == 2 ? -0.6f : 0f;      // foge para o lado oposto da corrente arrebentada
            float lvK = 0.65f + 0.09f * level;                         // mais evoluída, fuga mais violenta
            esc *= lvK;
            gx = e * (0.012f + 0.03f * ten) * MathF.Sin(t * 31f) * lvK + esc * side * 0.12f;
            gy = lift + esc * 0.14f + e * 0.01f * MathF.Sin(t * 23f) * ten;
            _esc = esc;
        }
        float cy = lift * 0.5f;              // centro das auras
        float ea = level >= Lustrosa ? Math.Min(1f, e * 1.3f) : e; // aura mais intensa a partir da Lustrosa
        bool on = e > 0.001f;

        if (on && level >= Lendaria) LegendBack(e, t, gx, gy, cy, o);
        else if (level >= Lendaria && Kind == GemArt.Gelo && CBat.Length > 0)
            BatSwarm(0.75f, t * 0.45f, cy, false, o);   // encaixada: o bando continua voando, devagar
        else if (level >= Lendaria && Kind == GemArt.Corrompida && BallFrames.Length > 0 && MegaraMode == 2)
        {
            // Encaixada: os tentáculos ficam de fora, menores e preguiçosos, e os olhinhos continuam espiando.
            LegendBack(0.55f, t * 0.6f, gx, gy, cy, o);
            LegendEyes(0.7f, t, cy, o);
        }
        if (level >= Lendaria && HoleTex >= 0) BlackHole(e, t, cy, o);
        if (level >= Lendaria && Tesla3D >= 0) StormLegendBack(e, t, cy, o);
        if (level >= Lendaria && HaloGem >= 0) DiamondHalo(e, t, cy, o);
        if (on) AuraBack(ea, t, gx, gy, cy, o);
        if (Icicle.Length > 0) { IceCrown(e, t, o); IceBurst(e, t, level, o, false); }
        if (on && level >= Lendaria && Kind == GemArt.Corrompida && BallFrames.Length > 0 && MegaraMode == 2) LegendEyes(e, t, cy, o);
        if (on && level >= Lendaria && Kind == GemArt.Gelo) GeloLegendMid(e, t, cy, o);
        if (level >= Lendaria && Kind == GemArt.Gelo && GeloMode == 6 && CBat.Length == 0) IceWings(e, t, gx, gy, cy, true, o);
        // Chifres do Sangue Lendário: por cima da escuridão e atrás da bola, para ficarem sólidos.
        if (level >= Lendaria && Kind == GemArt.Sangue && (on || BloodVeins >= 0))
        {
            float ek = BloodVeins >= 0 ? 0.55f + 0.45f * e : e;   // 3D: gola e chifres sempre de pé
            // Gola alta de capa de vampiro (preta por fora, forro vermelho) abrindo atrás da bola.
            float flutter = 1f + 0.035f * MathF.Sin(t * 2.2f);
            // Olhos vermelhos se abrindo na escuridão, acima da gola (abrem, olham, piscam, somem).
            {
                float u = t / 7.5f; u -= MathF.Floor(u);
                float open = u < 0.12f ? 0f : u < 0.20f ? (u - 0.12f) / 0.08f : u < 0.62f ? 1f : u < 0.70f ? 1f - (u - 0.62f) / 0.08f : 0f;
                float blink = MathF.Abs(u - 0.41f) < 0.012f ? 0.15f : 1f;
                if (open > 0f) o.Add(new Spr(Eyes, 0, cy + 0.98f, 0.70f, 0.24f * open * blink, 0, e * open));
            }
            // Morcegos saindo de trás da gola (desenhados antes dela, então nascem escondidos).
            for (int k = 0; k < 8; k++)
            {
                float side = (k & 1) == 0 ? -1f : 1f;
                float u = t / 2.6f + k / 8f * 2f; u -= MathF.Floor(u);
                float px = side * (0.50f + 0.95f * u + 0.10f * MathF.Sin(u * 7f + k));
                float py = cy + 0.30f + 1.05f * u - 0.35f * u * u + 0.05f * MathF.Sin(t * 5f + k);
                float sz = (0.16f + 0.10f * Hash(k * 17 + 3)) * (0.7f + 0.5f * u);
                float a = u > 0.75f ? (1f - u) / 0.25f : 1f;
                o.Add(new Spr(BatFrame(t, k), px, py, sz * 1.4f, sz, side * -12f, e * a));
            }
            o.Add(new Spr(Collar, 0, cy - 0.05f, 2.0f * flutter * CollarScale, 1.9f * CollarScale, 0, Math.Max(e, ek)));
            o.Add(new Spr(M1, 0, cy + 0.02f, 1.25f, 1.25f, 0, Math.Max(e, ek)));      // chifres menores
        }
        bool killGlowAfterBall = Kind == GemArt.Sangue && KillAge < KillAbsorbLen;
        if (BallFrames.Length > 0)
        {
            // Gosma viva: escorre devagar em repouso e se agita com a Corrente ativa (dois quadros misturados, sem saltos).
            float bp = t * (EnergyOrb ? 0.30f + 0.40f * e : 0.22f + 0.35f * e) + KillBoost(); bp -= MathF.Floor(bp);
            float fpos = bp * BallFrames.Length; int b0 = (int)fpos % BallFrames.Length, b1 = (b0 + 1) % BallFrames.Length;
            float bsz = 1f + 0.022f * breath * (0.4f + 0.6f * e);   // a gosma incha e murcha com a respiração
            if (EnergyOrb) bsz *= Kind == GemArt.Tempestade ? 1.65f : 1.40f;   // esferas de energia são maiores que a pedra das outras
            o.Add(new Spr(BallFrames[b0], 0, 0, bsz, bsz, 0, 1));
            o.Add(new Spr(BallFrames[b1], 0, 0, bsz, bsz, 0, fpos - MathF.Floor(fpos)));
            if (BallGlow.Length > 0 && e > 0.01f)
            {
                // Luz do olho aceso refletindo na gosma (pulsa com a respiração).
                float gl = e * (0.75f + 0.25f * breath);
                o.Add(new Spr(BallGlow[b0], 0, 0, bsz, bsz, 0, gl * (1f - (fpos - MathF.Floor(fpos)))));
                o.Add(new Spr(BallGlow[b1], 0, 0, bsz, bsz, 0, gl * (fpos - MathF.Floor(fpos))));
            }
        }
        else o.Add(new Spr(Ball, 0, 0, 1, 1, 0, 1));
        if (killGlowAfterBall)
        {
            // Sangue absorvido: veias da hematita e poça do encaixe acendem (por cima da bola, atrás da joia).
            float kq = KillAge / KillAbsorbLen, kf = 1f - kq;
            if (BloodVeins >= 0) o.Add(new Spr(BloodVeins, 0, 0, 1, 1, 0, kf));
        }
        if (Filaments.Length > 0 && !EnergyOrb) PlasmaGlobe(e, t, o);
        if (GlobeShell >= 0 && !EnergyOrb)
        {
            var (sc3, st3, cyc3) = Storm(t, e);
            if (st3 >= 0f || (st3 < 0f && sc3 < 0.15f && e > 0.05f))
            {
                // Descarga: o vidro trinca com eletricidade onde o raio bate e a trinca vai apagando.
                float age = st3 >= 0f ? st3 * 0.16f : 0.16f + (t / 2.4f - MathF.Floor(t / 2.4f));
                float a3 = Math.Max(0f, 1f - age / 0.55f);
                int ci = (cyc3 + (st3 >= 0f ? 0 : -1)) % StormCrack.Length; if (ci < 0) ci += StormCrack.Length;

            }
            o.Add(new Spr(GlobeShell, 0, 0, 1, 1, 0, 1f));
        }
        if (Veins >= 0)
        {
            // Veias de corrupção na superfície: se espalham (aparecem mais) com a Corrente ativa.
            float va = Kind == GemArt.Corrompida ? (0.30f + 0.55f * e) * (0.6f + 0.4f * breath) : Kind == GemArt.Gelo ? 0.45f + 0.45f * beat : Kind == GemArt.Caos ? 0.35f + 0.25f * MathF.Sin(t * 1.3f) + 0.4f * beat : 0.75f + 0.25f * MathF.Sin(t * 1.6f);
            float vs = Kind == GemArt.Corrompida ? 0.92f + 0.08f * e : Kind == GemArt.Gelo ? 1f + 0.015f * beat : 1f;
            o.Add(new Spr(Veins, 0, 0, vs, vs, 0, va));
        }
        if (InnerA >= 0 && !OpaqueBall)
        {
            // Poder obscuro: duas camadas girando em sentidos opostos e oscilando de intensidade.
            float osc = 0.55f + 0.45f * MathF.Sin(t * 1.9f) * MathF.Sin(t * 0.7f + 1f);
            float hb = 0.75f + 0.25f * beat;
            o.Add(new Spr(InnerA, 0, 0, 1f + 0.03f * beat, 1f + 0.03f * beat, t * 23f, (0.4f + 0.4f * osc + 0.25f * beat) * hb));
            o.Add(new Spr(InnerB, 0, 0, 1, 1, -t * 31f, (0.3f + 0.55f * (1f - osc) + 0.2f * beat) * hb));
        }
        if (Kind == GemArt.Gelo && GeloMode == 6 && !OpaqueBall) o.Add(new Spr(IceShell, 0, 0, 1, 1, 0, 0.8f));
        if (Kind == GemArt.Gelo && GeloMode == 1)
        {
            // Lago congelado: rachaduras se espalham a cada batida e congelam de novo.
            float bp = t * (40f + 26f * e) / 60f; int bn = (int)MathF.Floor(bp); float bf = bp - bn;
            int stage = bn % 5;
            o.Add(new Spr(IceShell, 0, 0, 1, 1, 0, 1f));
            if (stage < 4) o.Add(new Spr(LakeCracks[stage], 0, 0, 1, 1, 0, 0.55f + 0.45f * e));
            else o.Add(new Spr(LakeCracks[3], 0, 0, 1, 1, 0, (0.55f + 0.45f * e) * (1f - bf)));
        }
        else if (Kind == GemArt.Gelo && GeloMode == 3)
        {
            // Olho do furacão de neve visto de cima: nuvens em espiral, mais rápidas quando ativa.
            o.Add(new Spr(StormA, 0, 0, 1, 1, -t * (18f + 70f * e), 1f));
            o.Add(new Spr(StormB, 0, 0, 1, 1, -t * (31f + 110f * e) + 40f, 0.8f));
            o.Add(new Spr(IceShell, 0, 0, 1, 1, 0, 0.7f));
        }
        else if (SnowDot >= 0)
        {
            // Globo de neve: flocos girando e caindo dentro da bola, sob a casca de gelo.
            for (int k = 0; k < 14; k++)
            {
                float h1 = Hash(k * 7 + 1), h2 = Hash(k * 13 + 5);
                float ang = t * (0.6f + 0.8f * h1) * (1f + 1.5f * e) + k * 2.4f;
                float r = 0.06f + 0.30f * h2;
                float fy = 0.36f - Frac(t * (0.07f + 0.05f * h1) * (1f + e) + h2) * 0.72f;
                float fx = MathF.Cos(ang) * r;
                if (fx * fx + fy * fy > 0.40f * 0.40f) continue;
                float depth = 0.5f + 0.5f * MathF.Sin(ang);
                float sz = (0.025f + 0.025f * Hash(k * 3)) * (0.7f + 0.5f * depth);
                o.Add(new Spr(SnowDot, fx, fy, sz, sz, 0, 0.45f + 0.5f * depth));
            }
            o.Add(new Spr(IceShell, 0, 0, 1, 1, 0, 1f));
        }
        if (IceCrack.Length > 0) IceEnergy(e, t, o);
        if (BloodVeins >= 0) o.Add(new Spr(BloodVeins, 0, 0, 1, 1, 0, Math.Min(1f, (0.25f + 0.55f * beat) * (0.55f + 0.45f * e))));   // veias pulsando na hematita
        if (ChaosCrackNet >= 0 && !EnergyOrb) o.Add(new Spr(ChaosCrackNet, 0, 0, 1, 1, 0, 0.35f + 0.25f * MathF.Sin(t * 2.2f) * MathF.Sin(t * 0.9f + 1f) + 0.35f * e));   // fendas de energia na pedra
        if (EnergyOrb) { }   // esfera de energia: sem encaixe esculpido nem sombra
        else if (Socket >= 0)
        {
            // Encaixe esculpido na pedra (sempre ali; a joia o cobre quando está encaixada).
            o.Add(new Spr(Socket, 0, 0, 1, 1, 0, 1f));
            if (on)
            {
                o.Add(new Spr(SocketPoolTex, 0, 0, 1, 1, 0, e * (0.70f + 0.30f * beat)));   // sangue no fundo, pulsando
                if (Kind == GemArt.Luz && EnergyA >= 0) o.Add(new Spr(EnergyA, 0, 0, 1, 1, 0, e * (0.75f + 0.25f * MathF.Sin(t * 3f))));   // energia acesa no encaixe, na cor da pedra
                if (VeinB >= 0) o.Add(new Spr(VeinB, 0, 0, 1, 1, 0, e * beat * 0.8f));
                if (GooLid.Length > 0)
                {
                    // A gosma se abre puxando um lábio grosso para os lados (e fecha de volta ao desativar).
                    float op = MathF.Pow(e, 0.7f) * (GooLid.Length - 1);
                    int l0 = Math.Min((int)op, GooLid.Length - 1), l1 = Math.Min(l0 + 1, GooLid.Length - 1);
                    o.Add(new Spr(GooLid[l0], 0, 0, 1, 1, 0, 1f));
                    if (l1 != l0) o.Add(new Spr(GooLid[l1], 0, 0, 1, 1, 0, op - l0));
                }
                o.Add(new Spr(Shadow, 0.05f * e, lift - 0.07f * e, s, s, 0, 0.45f * e));
            }
        }
        else if (on)
        {
            o.Add(new Spr(Hole, 0, 0, 1, 1, 0, e));
            o.Add(new Spr(Shadow, 0.05f * e, lift - 0.07f * e, s, s, 0, 0.4f * e));
            // Energia da cor da joia ondulando dentro do buraco (duas texturas se alternando).
            float w = 0.5f + 0.5f * MathF.Sin(t * 2.1f);
            float pulseE = 0.88f + 0.12f * MathF.Sin(t * 3.3f);
            o.Add(new Spr(EnergyA, 0, 0, 1, 1, 0, e * pulseE));          // sempre acesa
            o.Add(new Spr(EnergyB, 0, 0, 1, 1, 0, e * w * 0.85f));      // ondulação por cima
            // Rachaduras saindo do buraco, brilho pulsando.
            if (VeinA >= 0)
            {
                // Veias no fundo do buraco, pulsando com o coração.
                o.Add(new Spr(VeinA, 0, 0, 1, 1, 0, e * 0.9f));
                o.Add(new Spr(VeinB, 0, 0, 1, 1, 0, e * beat));
            }
            else o.Add(new Spr(Cracks, 0, 0, 1, 1, 0, e * (0.7f + 0.3f * MathF.Sin(t * 4.1f + 1f))));
        }
        if (LinkFace >= 0) Chains(e, t, gx, gy, s, gemRot, strain, o);
        if (MLinkFace >= 0 && !EnergyOrb) MagicChains(e, t, gx, gy, s, fight, o);
        if (GooStrand.Length > 0 && e > 0.02f) GooStrands(e, t, gx, gy, s, o);
        if (Iris >= 0) LiveEye(e, t, gx, gy, s, breath, o, GemFrames.Length > 0 ? 1 : 3);   // 3D: o olho vai por cima da pedra (abaixo)
        if (GarEyes >= 0) Gargoyle(e, t, gx, gy, s, on && level >= Lendaria, o, false);
        int gemTex = level >= Lapidada ? Gem2 : Gem;
        int batGlow = -1;
        if (GemFrames.Length > 0)
        {
            // Pedra 3D: balança devagar de um lado para o outro (mais rápido ativa), mostrando as facetas.
            float yaw = MathF.Sin(t * (0.7f + 0.5f * e)) * 0.5f * (e * e * (3f - 2f * e)) + 0.5f;   // parada quando encaixada
            gemTex = GemFrames[Math.Clamp((int)MathF.Round(yaw * (GemFrames.Length - 1)), 0, GemFrames.Length - 1)];
        }
        if (CBat.Length > 0)
        {
            // Morcego de cristal: encaixado, fica parado de asas abertas dentro do encaixe;
            // ao ativar sobe e bate as asas (fechando até a metade e abrindo de novo).
            float flap = 0.5f - 0.5f * MathF.Cos(t * 3.4f);
            float op = 1f - 0.55f * flap * (e * e * (3f - 2f * e));
            gemTex = CBat[Math.Clamp((int)MathF.Round(op * (CBat.Length - 1)), 0, CBat.Length - 1)];
            // Começo da subida: ainda abraçado na curva da pedra, descolando aos poucos.
            float bend = 1f - Math.Clamp(e / 0.30f, 0f, 1f);
            int gi = Math.Clamp((int)MathF.Round(op * (CBat.Length - 1)), 0, CBat.Length - 1);
            if (CBatBend.Length > 0 && bend > 0.125f) { int bi2 = Math.Clamp((int)MathF.Round((1f - bend) * CBatBend.Length), 0, CBatBend.Length - 1); gemTex = CBatBend[bi2]; gi = CBat.Length + bi2; }
            batGlow = gi;
        }
        if (VampInner >= 0) o.Add(new Spr(VampInner, gx, gy, s, s, gemRot, 1));   // 3D: o vampiro fica dentro, o gelo transparente vai por cima
        if (CoreFrames.Length > 0)
        {
            // Estrela de luz: dois quadros misturados, os raios pulsam e escorrem (mais vivos com a Corrente ativa).
            float sp = t * (Kind == GemArt.Tempestade ? 0.6f + 0.6f * e : 0.25f + 0.35f * e) + KillBoost() * 0.7f; sp -= MathF.Floor(sp);   // o relâmpago tremula rápido
            float sf = sp * CoreFrames.Length; int s0 = (int)sf % CoreFrames.Length, s1 = (s0 + 1) % CoreFrames.Length;
            float ss = Kind == GemArt.Tempestade ? 1.65f * (1f + 0.03f * e) : s * 2.0f * (1f + 0.04f * MathF.Sin(t * 2.3f) + 0.08f * e);   // tempestade: arcos na escala do anel   // maior que o sol: os raios saem para fora do disco
            if (Kind == GemArt.Tempestade)
            {
                // Relâmpago não se mistura: cada quadro aparece inteiro, com um piscar no começo de cada um.
                float fq = sf - MathF.Floor(sf);
                o.Add(new Spr(CoreFrames[s0], gx, gy, ss, ss, 0, fq < 0.15f ? 1f : 0.75f + 0.25f * (1f - fq)));
            }
            else
            {
                o.Add(new Spr(CoreFrames[s0], gx, gy, ss, ss, 0, 1f));
                o.Add(new Spr(CoreFrames[s1], gx, gy, ss, ss, 0, sf - MathF.Floor(sf)));
            }
        }
        else if (!EnergyOrb) o.Add(new Spr(gemTex, gx, gy, s, s, gemRot, 1));
        if (GemCoreFrames.Length > 0)
        {
            // Núcleo de plasma: quadros misturados (as labaredas escorrem sem salto); cresce e acelera com a Corrente.
            float gp = t * (0.45f + 0.45f * e) + KillBoost(); gp -= MathF.Floor(gp);
            float gf = gp * GemCoreFrames.Length; int gi = (int)gf % GemCoreFrames.Length, gj = (gi + 1) % GemCoreFrames.Length;
            float gs = s * 1.6f * (1f + 0.10f * e + 0.04f * MathF.Sin(t * 3.1f));   // pulsar: jatos cruzam o anel
            o.Add(new Spr(GemCoreFrames[gi], gx, gy, gs, gs, 0, 1f));
            o.Add(new Spr(GemCoreFrames[gj], gx, gy, gs, gs, 0, gf - MathF.Floor(gf)));
        }
        if (Iris >= 0 && GemFrames.Length > 0) LiveEye(e, t, gx, gy, s, breath, o, 2);
        if (RayFrames.Length > 0)
        {
            // Raios girando devagar (mais rápido com a Corrente ativa); 12 quadros cobrem o intervalo entre dois raios.
            // Parados (alinhados com o encaixe) quando inativa; ao ativar começam a girar e, ao desativar, voltam ao lugar.
            float ph = t * 0.35f; ph -= MathF.Floor(ph);
            ph *= e * e * (3f - 2f * e);
            // Quadro mais próximo + o resto girando o próprio sprite: movimento contínuo, sem saltos.
            float fpos = ph * RayFrames.Length; int fi = (int)fpos;
            float rest = (fpos - fi) / RayFrames.Length * 45f;
            o.Add(new Spr(RayFrames[fi % RayFrames.Length], gx, gy, s, s, gemRot + rest, 1f));
        }
        if (IceGlowA >= 0) TrueIce(e, t, gx, gy, s, o, on && level >= Lendaria);
        if (GarEyes >= 0) Gargoyle(e, t, gx, gy, s, on && level >= Lendaria, o, true);
        if (FlameInA >= 0) ChaosCrystal(e, t, gx, gy, s, o);
        if (OrbRune >= 0 && !EnergyOrb) RuneOrb(e, t, gx, gy, s, fight, o);
        if (BoltCore >= 0 && !EnergyOrb) LiveBolt(e, t, gx, gy, s, on && level >= Lendaria, cy, o);
        if (level >= Lendaria && Kind == GemArt.Gelo && GeloMode == 6 && CBat.Length == 0) IceWings(e, t, gx, gy, cy, false, o);
        if (Liquid.Length > 0)
        {
            // O sangue fica nivelado com o "chão": compensa a rotação da gota e balança atrasado.
            float slosh = 4f * MathF.Sin(t * 1.3f) + e * 14f * MathF.Sin(t * 8f - 0.9f) - gemRot * 0.6f;
            float tilt = -gemRot + slosh;
            int li = (int)MathF.Round(tilt / LiquidStep) + Liquid.Length / 2;
            li = Math.Clamp(li, 0, Liquid.Length - 1);
            if (GemFrames.Length == 0) o.Add(new Spr(Liquid[li], gx, gy, s, s, gemRot, 1f));
            if (GemFrames.Length == 0) o.Add(new Spr(GemGlow, gx, gy, s * 1.05f, s * 1.05f, 0, 0.12f + 0.38f * beat));   // coração batendo dentro
            if (GemFrames.Length == 0) o.Add(new Spr(GlassTop, gx, gy, s, s, gemRot, 1f));
        }
        if (Shine.Length > 0 && GemFrames.Length == 0)
        {
            // Brilho reluzente em loop: uma faixa de luz cruza o cristal e depois descansa.
            float u = t / 2.6f; u -= MathF.Floor(u);
            if (u < 0.35f)
            {
                int fi = Math.Min(Shine.Length - 1, (int)(u / 0.35f * Shine.Length));
                o.Add(new Spr(Shine[fi], gx, gy, s, s, 0, 0.9f));
            }
            // Cintilação numa das pontas, trocando a cada ciclo.
            int cyc = (int)MathF.Floor(t / 1.3f);
            float v = t / 1.3f - cyc;
            float tw = MathF.Sin(MathF.PI * Math.Min(1f, v / 0.5f));
            if (v < 0.5f && Glint >= 0 && TipX.Length > 0)
            {
                int tipI = (int)(Hash(cyc * 31 + Kind) * TipX.Length) % TipX.Length;
                float gsz = 0.30f * tw;
                o.Add(new Spr(Glint, gx + TipX[tipI] * 0.5f * s, gy + TipY[tipI] * 0.5f * s, gsz, gsz, 0, tw));
            }
        }
        if (level >= Radiante && GemFrames.Length == 0)   // luz interna pulsando, mesmo encaixada (só no clássico: na pedra 3D esbranquiçava)
            o.Add(new Spr(GemGlow, gx, gy, s * 1.1f, s * 1.1f, 0, 0.30f + 0.20f * MathF.Sin(t * 2.2f) + 0.2f * e));
        if (on) AuraFront(ea, t, level, o);
        if (KillAge < KillAbsorbLen) KillAbsorb(KillAge, t, gx, gy, cy, o);
        if (Icicle.Length > 0) IceBurst(e, t, level, o, true);
        if (Kind == GemArt.Caos && EnergyOrb) ChaosImplode(e, t, level, gx, gy, o);
        if (GlobeShell >= 0) StormBurst(e, t, level, gx, gy, o);
        if (BloodVeins >= 0) BloodBurst(e, t, level, gx, gy, o);
        if (LuzBeam >= 0) SunFlare(e, t, level, gx, gy, o);
        if (GooBlob >= 0) GooSplash(e, t, level, gx, gy, o);
        if (level >= Lendaria && Tesla3D >= 0) StormLegendFront(e, t, cy, o);
        if (on && level >= Lendaria) LegendFront(e, t, cy, o);
        else if (level >= Lendaria && Kind == GemArt.Gelo && CBat.Length > 0) BatSwarm(0.75f, t * 0.45f, cy, true, o);
        if (on && level >= Radiante) Shards(e, t, cy, o);
        if (flash > 0.001f)
        {
            float g = 1f + (1f - flash) * 1.2f;
            o.Add(new Spr(Halo, 0, cy, 2.4f * g, 2.4f * g, 0, flash));
            o.Add(new Spr(GemGlow, gx, gy, s * (1f + (1f - flash) * 0.6f), s * (1f + (1f - flash) * 0.6f), 0, flash));
        }
    }

    /// <summary>
    /// Três correntes prendendo a joia à bola (ancoradas na borda de baixo).
    /// Encaixada: ficam frouxas, cruzando a joia. Solta: esticam enquanto ela tenta fugir.
    /// </summary>
    void Chains(float e, float t, float gx, float gy, float s, float rot, float strain, List<Spr> o)
    {
        // Pontos de fixação na borda da bola: alto à esquerda, direita e baixo à esquerda.
        float[] anchors = { 138f, 2f, 229f };
        float[] attX = { -0.17f, 0.19f, -0.06f }, attY = { 0.02f, -0.12f, -0.32f };   // lado esquerdo, lado direito e base da gota
        float cr = MathF.Cos(rot * MathF.PI / 180f), sr = MathF.Sin(rot * MathF.PI / 180f);
        for (int c = 0; c < 3; c++)
        {
            float a = anchors[c] * MathF.PI / 180f;
            float ax = MathF.Cos(a) * 0.42f, ay = MathF.Sin(a) * 0.42f;
            float px = attX[c] * s, py = attY[c] * s;
            float bx = gx + px * cr - py * sr, by = gy + px * sr + py * cr;
            float dx = bx - ax, dy = by - ay;
            float len = MathF.Sqrt(dx * dx + dy * dy);
            if (len < 0.02f) continue;
            float slack = (1f - e) * 0.04f + 0.012f * MathF.Sin(t * 4f + c);   // frouxa encaixada, esticada solta
            int n = Math.Max(3, (int)(len / 0.058f));
            float ang = MathF.Atan2(dy, dx) * 180f / MathF.PI;
            bool is3d = ChainAnchor >= 0;
            if (is3d)
            {
                // Sombra da corrente sobre a pedra (dá a sensação de que ela está em cima, em 3D).
                for (int i = 1; i <= n; i++)
                {
                    float u = i / (float)n, sag = slack * 4f * u * (1f - u);
                    float x = ax + dx * u, y = ay + dy * u - sag, sc = 0.85f + 0.35f * u;
                    float lift = 0.010f + 0.022f * u;                              // mais alta perto da gota, sombra mais longe
                    o.Add(new Spr(ShadowDot, x + lift, y - lift * 1.4f, 0.16f * sc, 0.12f * sc, ang, 0.55f));
                }
                o.Add(new Spr(ShadowDot, ax + 0.01f, ay - 0.02f, 0.22f, 0.16f, 0, 0.6f));
                o.Add(new Spr(ChainAnchor, ax, ay - 0.01f, 0.19f, 0.19f, a * 180f / MathF.PI + 90f, 1f));   // olhal chumbado na pedra
            }
            else o.Add(new Spr(LinkFace, ax, ay, 0.13f, 0.13f, 0, 1f));      // argola presa na bola
            for (int i = 1; i <= n; i++)
            {
                float u = i / (float)n;
                float sag = slack * 4f * u * (1f - u);
                float x = ax + dx * u, y = ay + dy * u - sag;
                // Cada elo alterna: de frente (oval) e de lado (barra).
                bool face = (i & 1) == 0;
                float lw = face ? 0.125f : 0.110f, lh = face ? 0.088f : 0.044f;
                int tex = face ? LinkFace : LinkEdge;
                if (is3d)
                {
                    // Elos 3D: a textura já tem a proporção; maiores perto da gota (mais perto da câmera)
                    // e cada um levemente torcido, como corrente de verdade.
                    float sc = 0.85f + 0.35f * u;
                    lw = lh = 0.17f * sc;
                    int tw = (int)(Hash(i * 7 + c * 13) * LinkVariants.Length);
                    if (!face && LinkVariants.Length > 0) tex = LinkVariants[tw];
                }
                o.Add(new Spr(tex, x, y, lw, lh, ang, 1f));
                // Tensão: os elos esquentam (mais perto da gota, mais quentes).
                if (strain > 0.01f) o.Add(new Spr(face ? HotFace : HotEdge, x, y, ChainAnchor >= 0 ? lw : lw * 1.15f, ChainAnchor >= 0 ? lh : lh * 1.25f, ang, strain * (0.45f + 0.55f * u)));
            }
            // Faíscas saindo da argola quando a corrente está no limite.
            if (strain > 0.25f)
                for (int k = 0; k < 3; k++)
                {
                    float u2 = t * 3.2f + k / 3f + c * 0.29f; int cyc = (int)MathF.Floor(u2); float p = u2 - cyc;
                    float sa = a + (Hash(cyc * 13 + k * 7 + c) - 0.5f) * 2.2f;
                    float dist = 0.05f + 0.22f * p;
                    float sx = ax + MathF.Cos(sa) * dist, sy = ay + MathF.Sin(sa) * dist - 0.10f * p * p;
                    o.Add(new Spr(Spark, sx, sy, 0.09f * (1f - p), 0.035f, sa * 180f / MathF.PI, strain * (1f - p)));
                }
        }
    }

    /// <summary>
    /// Corrompida: tentáculos erguendo o olho (atrás) e o olho vivo: esclera, íris girando,
    /// pupila em fenda que olha em volta, pálpebras de escamas. A moldura (Gem) vem por cima.
    /// </summary>
    /// <summary>Quadro do tentáculo k: no 3D, ondas de gosma correndo pela peça; no clássico, a textura fixa.</summary>
    int TentTex(int k, float t, float e)
    {
        if (TentFrames.Length == 0) return k == 0 ? M4 : k == 1 ? M5 : M6;
        float p = t * (1.2f + 0.8f * e); p -= MathF.Floor(p);
        return TentFrames[k * 8 + Math.Min(7, (int)(p * 8f))];
    }

    /// <summary>Olhinhos da Lendária se abrindo e fechando na escuridão em volta.</summary>
    void LegendEyes(float e, float t, float cy, List<Spr> o)
    {
        for (int k = 0; k < 6; k++)
        {
            float u = t / 4.1f + k / 6f * 1.7f; int cyc = (int)MathF.Floor(u); float p = u - cyc;
            float open = p < 0.1f ? p / 0.1f : p < 0.55f ? 1f : p < 0.65f ? 1f - (p - 0.55f) / 0.1f : 0f;
            if (open <= 0f) continue;
            float ang = (Hash(k * 19 + cyc * 7) * 2f - 1f) * MathF.PI;
            float r = 0.80f + 0.45f * Hash(k * 3 + cyc * 13);
            float sz = 0.22f + 0.10f * Hash(k * 5 + cyc);
            o.Add(new Spr(MiniEye, MathF.Cos(ang) * r, cy + MathF.Sin(ang) * r * 0.85f, sz * 1.6f, sz * open, 0, e));
        }
    }

    /// <summary>
    /// Coroa de estalactites: ao ativar, pontas de gelo brotam da borda da pedra, uma depois da outra (as de cima
    /// para fora como uma coroa, as de baixo penduradas); as de baixo pingam gotas.
    /// </summary>
    void IceCrown(float e, float t, List<Spr> o)
    {
        if (e < 0.01f) return;
        const int NT = 9, NB = 4;
        for (int k = 0; k < NT + NB; k++)
        {
            bool top = k < NT;
            float ad = top ? 18f + 144f * k / (NT - 1) : 235f + 70f * (k - NT) / (NB - 1);
            float a = ad * MathF.PI / 180f;
            float g = Clamp01((e - 0.04f * k) / 0.45f); g = g * g * (3f - 2f * g);
            if (g <= 0f) continue;
            float baseLen = top ? 0.26f + 0.16f * Hash(k * 7 + 3) * (1f - MathF.Abs(MathF.Cos(a)) * 0.6f) : 0.30f + 0.12f * Hash(k * 5);
            float len = baseLen * g;
            float dirA = top ? a : -MathF.PI / 2f + (a + MathF.PI / 2f) * 0.25f;        // as de baixo pendem quase retas
            float r0 = 0.44f;
            float bx = MathF.Cos(a) * r0, by = MathF.Sin(a) * r0;
            float cx2 = bx + MathF.Cos(dirA) * len * 0.45f, cy2 = by + MathF.Sin(dirA) * len * 0.45f;
            float rot = dirA * 180f / MathF.PI + 90f;
            o.Add(new Spr(Icicle[k % Icicle.Length], cx2, cy2, len, len, rot, Math.Min(1f, g * 1.2f)));
            if (!top && g > 0.95f && IceDrop >= 0)
            {
                // Gota se formando na ponta, solta e cai.
                float u = t / (1.6f + 0.5f * Hash(k)) + Hash(k * 3); u -= MathF.Floor(u);
                float tx = bx + MathF.Cos(dirA) * len * 0.95f, ty = by + MathF.Sin(dirA) * len * 0.95f;
                float sz = u < 0.6f ? 0.03f + 0.05f * (u / 0.6f) : 0.08f;
                float fy = u < 0.6f ? 0f : Sq((u - 0.6f) / 0.4f) * 0.8f;
                o.Add(new Spr(IceDrop, tx, ty - sz * 0.4f - fy, sz * 0.8f, sz, 0, e * (u > 0.9f ? (1f - u) / 0.1f : 1f)));
            }
        }
    }

    /// <summary>
    /// Explosão de gelo ao ligar a Corrente: a pedra solta um anel de estilhaços 3D girando, uma onda de geada
    /// e uma névoa fria que se espalha. front = estilhaços (na frente); senão névoa e onda (atrás).
    /// </summary>
    void IceBurst(float e, float t, int level, List<Spr> o, bool front)
    {
        int li = Math.Clamp(level, 0, 7);
        if (!front)
        {
            if (_prevE[li] < 0.02f && e >= 0.02f && t > _prevT[li]) _burstAt[li] = t;   // só ao ligar de verdade (não no mesmo quadro)
        _prevT[li] = t;
            _prevE[li] = e;
        }
        float p = (t - _burstAt[li]) / 1.1f;
        if (p < 0f || p > 1f) return;
        float q = 1f - (1f - p) * (1f - p) * (1f - p);            // sai rápido e desacelera
        if (!front)
        {
            float sz = 0.9f + 2.2f * q;
            o.Add(new Spr(FrostRing, 0, 0.05f, sz, sz, 0, (1f - p) * 0.9f));
            for (int k = 0; k < 8; k++)
            {
                float a = k / 8f * MathF.Tau + 0.4f;
                float r = 0.35f + 0.75f * q;
                o.Add(new Spr(Mist, MathF.Cos(a) * r, 0.05f + MathF.Sin(a) * r * 0.8f, 0.6f + 0.6f * q, 0.45f + 0.4f * q, 0, (1f - p) * 0.55f));
            }
            o.Add(new Spr(Halo, 0, 0.05f, 1.6f + 0.8f * q, 1.6f + 0.8f * q, 0, (1f - p) * (1f - p) * 0.9f));
            return;
        }
        for (int k = 0; k < 16; k++)
        {
            float a = k / 16f * MathF.Tau + Hash(k * 13) * 0.35f;
            float d = (0.45f + (0.55f + 0.45f * Hash(k * 7)) * q);
            float x = MathF.Cos(a) * d, y = 0.05f + MathF.Sin(a) * d - p * p * 0.25f;
            float sz = (0.10f + 0.08f * Hash(k * 3)) * (1f - 0.4f * p);
            o.Add(new Spr(IceShard[k % IceShard.Length], x, y, sz, sz, a * 57.3f - 90f + p * 300f * (k % 2 == 0 ? 1 : -1), Math.Min(1f, (1f - p) * 1.6f)));
        }
    }

    /// <summary>
    /// Lendária da Tempestade: estrelas binárias. Duas estrelinhas de plasma orbitam a esfera numa órbita inclinada
    /// (a de trás é desenhada antes da esfera, a da frente depois); com a Corrente, raios pulam delas para o anel.
    /// </summary>
    void Binary(float e, float t, float cy, bool front, List<Spr> o)
    {
        if (SatFrames.Length == 0) return;
        int fr = (int)MathF.Floor(t * 12f);
        for (int k = 0; k < 2; k++)
        {
            float ang = t * (0.45f + 0.55f * e) + k * MathF.PI;
            float depth = MathF.Sin(ang);                    // >0: na frente
            if ((depth > 0f) != front) continue;
            float x = MathF.Cos(ang) * 1.30f, y = cy * 0.5f + 0.10f + depth * 0.32f;
            float sz = 0.50f * (1f + 0.18f * depth);
            float ff = t * 1.1f + k * 0.5f; float fp = (ff - MathF.Floor(ff)) * SatFrames.Length;
            int i0 = (int)fp % SatFrames.Length, i1 = (i0 + 1) % SatFrames.Length;
            float dim = 0.75f + 0.25f * (depth + 1f) * 0.5f;
            o.Add(new Spr(SatFrames[i0], x, y, sz, sz, 0, dim));
            o.Add(new Spr(SatFrames[i1], x, y, sz, sz, 0, dim * (fp - MathF.Floor(fp))));
            // raio para o anel (mais frequente com a Corrente ativa)
            if (Lightning.Length > 0 && Hash(fr * 17 + k * 5) < (e > 0.01f ? 0.25f + 0.45f * e : 0.06f))
            {
                float d = MathF.Sqrt(x * x + y * y);
                Strike(x, y, x / d * 0.92f, y / d * 0.92f, 0.16f, fr + k * 3, Math.Max(0.5f, e) * dim, o);
            }
        }
    }

    /// <summary>
    /// Lendária da Tempestade: duas bobinas de Tesla de cobre sempre de pé ao lado da pedra. Encaixada, só um arco
    /// pequeno estala no topo de vez em quando; ativa, a energia sobe pelos anéis e arcos ligam as bobinas ao globo.
    /// </summary>
    void TeslaCoils(float e, float t, float cy, List<Spr> o)
    {
        var (c, _, _) = Storm(t, e);
        int fr = (int)MathF.Floor(t * 14f);
        float yb = cy * e + 0.10f;
        for (int sd = -1; sd <= 1; sd += 2)
        {
            float tx = sd * (0.90f + 0.17f), ty = yb + 0.58f;
            if (e > 0.01f) Strike(tx, ty, sd * 0.40f, 0.22f, 0.20f + 0.08f * c, fr + (sd > 0 ? 7 : 0), e * (0.75f + 0.25f * MathF.Sin(t * 20f + sd)), o);
            o.Add(new Spr(Tesla3D, sd * 0.90f, yb, 0.72f, 1.55f, -sd * 16f, 1f));
            float up = t * (0.5f + 0.7f * e + 2.5f * c) + (sd > 0 ? 0.5f : 0f);
            for (int k = 0; k < 3; k++)
            {
                float ph = up - k * 0.28f; ph -= MathF.Floor(ph);
                float ga = MathF.Max(0f, 1f - ph * 2.2f);
                o.Add(new Spr(CoilRings[k], sd * 0.90f, yb, 0.72f, 1.55f, -sd * 16f, Math.Min(1f, (0.25f + 0.75f * e) * (0.05f + 0.2f * c + 0.9f * ga))));
            }
            int nArc = e > 0.01f ? 2 : 1;
            for (int k = 0; k < nArc; k++)
            {
                if (Hash(fr * 11 + k * 5 + sd * 3) > (e > 0.01f ? 0.35f + 0.6f * c : 0.12f)) continue;
                float ang = Hash(fr * 13 + k + sd) * MathF.Tau;
                float l = 0.12f + 0.18f * c;
                Strike(tx, ty, tx + MathF.Cos(ang) * l, ty + MathF.Sin(ang) * l * 0.8f, 0.10f, fr + k, Math.Max(0.6f, e), o);
            }
        }
    }

    // ───────────── Abate: o alvo é puxado até a joia e absorvido ─────────────
    public const float KillArrive = 0.75f;
    const int KillN = 16;
    /// <summary>Quando o abate chega na joia (algumas versões da Luz são mais lentas).</summary>
    public const float BloodSlow = 1.6f, StormSlow = 1.6f, ChaosSlow = 1.5f;
    /// <summary>Atraso irregular do item k: uns saem juntos, outros sozinhos (grupos de ~0.09).</summary>
    static float Stagger(int k, float step = 0.09f) => MathF.Floor(Hash(k * 31 + 7) * 4f) * step + Hash(k * 3 + 1) * step * 0.25f;
    /// <summary>Velocidade própria do item k (0.85 a 1.2).</summary>
    static float Pace(int k) => 0.85f + 0.35f * Hash(k * 17 + 3);
    static readonly float[] GrabDelay = { 0.06f, 0f, 0.06f, 0.15f };   // atraso de cada tentáculo (tempo normalizado)
    public float KillArriveT => Cosmic ? CosmicArrive : Kind == GemArt.Luz ? 1.3f : Kind == GemArt.Caos && KillRunes.Length > 0 ? (0.14f + KillArrive) * ChaosSlow : Kind == GemArt.Sangue && KillStreak >= 0 ? 0.75f * BloodSlow : KillGrab ? (0.92f + 0.15f) * 1.7f : Kind == GemArt.Gelo && CBat.Length > 0 ? 2.45f : Kind == GemArt.Tempestade && GlobeShell >= 0 ? 0.95f * StormSlow : KillArrive;
    public float KillDur => Cosmic ? CosmicArrive + 0.1f : Kind == GemArt.Luz ? 1.55f : Kind == GemArt.Caos && KillRunes.Length > 0 ? (0.32f + KillArrive * 1.2f) * ChaosSlow + 0.1f : Kind == GemArt.Luz ? KillArriveT + 0.65f : (Kind == GemArt.Gelo && CBat.Length > 0) || (Kind == GemArt.Tempestade && GlobeShell >= 0) ? KillArriveT + 0.35f : KillGrab ? (1.05f + 0.15f) * 1.7f : KillStreak >= 0 ? (Kind == GemArt.Sangue ? BloodSlow : 1.0f) : KillArrive + (KillCap >= 0 ? 0.55f : KillN * 0.035f);
    public float KillAbsorbLen => Cosmic ? CosmicAbsorb : Kind == GemArt.Luz ? 1.2f : Kind == GemArt.Caos && KillRunes.Length > 0 ? 1.4f : 1.1f;
    public const float KillAbsorbDur = 2.8f;   // o maior de todos (a barra usa para manter a joia redesenhando)

    /// <summary>Gosma: uma volta a mais no escoamento logo depois de absorver (fecha o ciclo, sem salto).</summary>
    float KillBoost()
    {
        if (KillAge >= KillAbsorbLen || KillAge < 0f) return 0f;
        float q = KillAge / KillAbsorbLen; return q * q * (3f - 2f * q);
    }

    int KillTex(int k) => Kind switch
    {
        GemArt.Gelo when IceShard.Length > 0 => IceShard[k % IceShard.Length],
        GemArt.Caos when KillRunes.Length > 0 => KillRunes[k % KillRunes.Length],
        _ => Particle >= 0 ? Particle : Halo,
    };

    static (float x, float y) Bez(float fx, float fy, float dx, float dy, float nx, float ny, float q, float arc, float wob)
    {
        float qe = q * q * (0.55f + 0.45f * q);
        float bend = 4f * q * (1f - q) * arc;
        return (fx + dx * qe + nx * (bend + wob), fy + dy * qe + ny * (bend + wob));
    }

    /// <summary>Intensidade do fogo sagrado: acende quando as runas entram (≈0.9 s), queima e vai baixando.</summary>
    float HolyFireK(float a)
    {
        float L = KillAbsorbLen, s0 = 0.85f;
        if (a < s0) return 0f;
        float q = (a - s0) / (L - s0);
        return q < 0.10f ? q / 0.10f : q > 0.60f ? Math.Max(0f, (1f - q) / 0.40f) : 1f;
    }

    /// <summary>Quadro do fogo (dois vizinhos misturados) desenhado com a base presa na pedra, crescendo com k.</summary>
    void FireLayer(int[] frames, float t, float speed, float gx, float gy, float size, float k, float alpha, List<Spr> o)
    {
        float ph = t * speed; ph -= MathF.Floor(ph);
        float fp = ph * frames.Length; int f0 = (int)fp % frames.Length, f1 = (f0 + 1) % frames.Length; float fr = fp - MathF.Floor(fp);
        float H = size * (0.35f + 0.65f * k);
        float cy2 = gy - 0.12f + 0.20f * H;   // base da textura (v = -0.40) presa na pedra                                 // base da textura (v = -0.25) presa na pedra
        o.Add(new Spr(frames[f0], gx, cy2, size, H, 0, alpha));
        o.Add(new Spr(frames[f1], gx, cy2, size, H, 0, alpha * fr));
    }

    /// <summary>Um véu (dois quadros vizinhos misturados), com a base presa embaixo da pedra.</summary>
    void VeilLayer(float t, float speed, float off, float x, float baseY, float w, float h, float rot, float alpha, List<Spr> o)
    {
        float ph = t * speed + off; ph -= MathF.Floor(ph);
        float fp = ph * Veil.Length; int f0 = (int)fp % Veil.Length, f1 = (f0 + 1) % Veil.Length; float fr = fp - MathF.Floor(fp);
        float cx = x - MathF.Sin(rot * MathF.PI / 180f) * h * 0.5f, cy2 = baseY + MathF.Cos(rot * MathF.PI / 180f) * h * 0.5f;
        o.Add(new Spr(Veil[f0], cx, cy2, w, h, rot, alpha));
        o.Add(new Spr(Veil[f1], cx, cy2, w, h, rot, alpha * fr));
    }


    /// <summary>
    /// Trajeto do abate (em pixels da tela, saindo de "from" até "to"), do jeito de cada elemento.
    /// p = segundos desde o abate; unit = tamanho do botão em pixels.
    /// </summary>
    /// <summary>
    /// Abate da Luz "Supernova invertida": o alvo implode num ponto (um anel de luz se fecha sobre ele), o ponto
    /// dispara como estrela cadente até a joia com um rastro longo e, ao chegar, o disco do buraco branco acelera.
    /// </summary>
    void ReverseNova(float p, float t, float fx, float fy, float tx, float ty, float dx, float dy, float nx, float ny, float dist, float unit, List<Spr> o)
    {
        float A = KillArriveT, q = p / A;
        float ang = MathF.Atan2(ty - fy, tx - fx) * 57.3f;
        const float IMP = 0.35f;
        if (q < IMP)
        {
            // implosão: anel se fechando e o ponto ficando cada vez mais brilhante
            float u = q / IMP;
            float rs = unit * (2.6f - 2.3f * u * u);
            if (LensTex >= 0) o.Add(new Spr(LensTex, fx, fy, rs, rs, u * 90f, MathF.Sin(u * MathF.PI) * 0.9f + 0.1f));
            if (Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * (0.4f + 0.6f * u), unit * (0.4f + 0.6f * u), 0, 0.5f + 0.5f * u));
            return;
        }
        if (q >= 1f) return;
        // estrela cadente: parte rápido e ainda acelera; rastro estica com a velocidade
        float v = (q - IMP) / (1f - IMP);
        float u2 = v * v * (1.5f - 0.5f * v);
        float hx = fx + (tx - fx) * u2, hy = fy + (ty - fy) * u2;
        float tail = Math.Min(u2, 0.15f + 0.45f * v);
        float sx = fx + (tx - fx) * (u2 - tail), sy = fy + (ty - fy) * (u2 - tail);
        float bl = MathF.Sqrt((hx - sx) * (hx - sx) + (hy - sy) * (hy - sy));
        for (int k = 0; k < 3; k++)
        {
            // rastro em camadas: mais curto e largo perto da cabeça, longo e fino atrás
            float f = 1f - k * 0.3f;
            float cx = hx - (hx - sx) * f * 0.5f, cy = hy - (hy - sy) * f * 0.5f;
            o.Add(new Spr(RibbonTex, cx, cy, bl * f + unit * 0.3f, unit * (0.18f + 0.16f * k), ang, 0.9f - k * 0.25f));
        }
        if (Halo >= 0) o.Add(new Spr(Halo, hx, hy, unit * 1.0f, unit * 1.0f, 0, 1f));
        // faíscas soltando da cabeça
        for (int k = 0; k < 3; k++)
        {
            float a2 = Hash((int)(t * 30f) * 3 + k) * MathF.Tau, l = unit * (0.3f + 0.3f * Hash(k + (int)(t * 30f)));
            o.Add(new Spr(RibbonTex, hx - MathF.Cos(a2) * l * 0.5f, hy - MathF.Sin(a2) * l * 0.5f, l, unit * 0.08f, a2 * 57.3f, 0.7f));
        }
    }

    /// <summary>
    /// Abate do Caos: espaguetificação. A essência do alvo estica numa fita roxa que vem até o buraco, dá voltas
    /// cada vez mais fechadas em volta dele (acelerando) e some no centro; a ponta é fina, a cauda ainda gorda.
    /// </summary>
    void Spaghetti(float p, float t, float fx, float fy, float tx, float ty, float dx, float dy, float nx, float ny, float dist, float unit, List<Spr> o)
    {
        float A = KillArriveT;
        float q = Math.Clamp(p / A, 0f, 1f);
        // o alvo sendo puxado: brilho roxo esticando na direção do buraco
        if (q < 0.5f && Halo >= 0)
        {
            float pull = q / 0.5f;
            o.Add(new Spr(Halo, fx + dx * 0.04f * pull, fy + dy * 0.04f * pull, unit * (0.9f + 0.3f * pull), unit * (0.9f - 0.4f * pull), MathF.Atan2(dy, dx) * 57.3f, 1f - pull * 0.6f));
        }
        if (p > A + 0.25f) return;
        float R0 = unit * 1.35f, dir = 1f;
        float th0 = MathF.Atan2(fy - ty, fx - tx);   // entra na órbita pelo lado de onde veio
        (float x, float y) Path(float tau)
        {
            // 0..0.4: vem do alvo até a órbita (curvando); 0.4..1: espiral fechando (2 voltas) até o centro
            if (tau < 0.4f)
            {
                float u = tau / 0.4f, ue = u * u * (3f - 2f * u);
                float ex = tx + MathF.Cos(th0) * R0, ey = ty + MathF.Sin(th0) * R0 * 0.55f;   // mesmo ponto onde a espiral começa
                float bx = fx + (ex - fx) * ue + nx * MathF.Sin(u * MathF.PI) * dist * 0.12f;
                float by = fy + (ey - fy) * ue + ny * MathF.Sin(u * MathF.PI) * dist * 0.12f;
                return (bx, by);
            }
            float w = (tau - 0.4f) / 0.6f;
            float th = th0 + dir * w * MathF.Tau * 2f;
            float r = R0 * MathF.Pow(1f - w, 1.3f);
            return (tx + MathF.Cos(th) * r, ty + MathF.Sin(th) * r * 0.55f);   // órbita achatada: no plano do disco
        }
        float qh = MathF.Pow(q, 1.6f);                          // acelera chegando perto
        float len = 0.10f + 0.30f * q;                          // estica com o tempo
        float qt = MathF.Max(0f, qh - len);
        float fadeEnd = p > A ? 1f - (p - A) / 0.25f : 1f;
        const int N = 26;
        var (px, py) = Path(qt);
        for (int i = 1; i <= N; i++)
        {
            float tau = qt + (qh - qt) * i / N;
            var (cx, cy) = Path(tau);
            float sx = cx - px, sy = cy - py, sl = MathF.Sqrt(sx * sx + sy * sy);
            if (sl > 1e-4f)
            {
                float k = i / (float)N;                         // 0 cauda .. 1 ponta
                float w = unit * (0.95f * (1f - k) + 0.14f) * (1f - 0.4f * q);   // cauda gorda, ponta fina
                float a = Math.Min(1f, (0.35f + 0.65f * k) * 1.2f) * fadeEnd;
                o.Add(new Spr(RibbonTex, (cx + px) * 0.5f, (cy + py) * 0.5f, sl * 2.2f + w * 0.9f, w, MathF.Atan2(sy, sx) * 57.3f, a * 0.85f));
            }
            px = cx; py = cy;
        }
        // brilho na ponta (a parte que está caindo)
        if (Halo >= 0 && qh < 0.999f) o.Add(new Spr(Halo, px, py, unit * 0.45f, unit * 0.45f, 0, fadeEnd));
    }

    public void KillTravel(float p, float t, float fx, float fy, float tx, float ty, float unit, List<Spr> o)
    {
        if (Cosmic) { CosmicTravel(p, t, fx, fy, tx, ty, unit, o); return; }
        float dx = tx - fx, dy = ty - fy, dist = MathF.Max(1f, MathF.Sqrt(dx * dx + dy * dy));
        float nx = -dy / dist, ny = dx / dist;
        if (Kind == GemArt.Gelo && CBat.Length > 0)
        {
            // A alma do alvo congela em cristais; um morceguinho de gelo sai da joia, agarra a alma e a traz.
            const float S = 1.7f; float pp = p / S, A = KillArriveT / S;
            float frz = Math.Clamp(pp / 0.35f, 0f, 1f);
            bool carried = pp >= 0.60f;
            float sx = fx, sy = fy;
            if (carried)
            {
                float q = Math.Clamp((pp - 0.60f) / (A - 0.60f), 0f, 1f), qe = q * q * (3f - 2f * q);
                var (bx, by) = Bez(fx, fy, dx, dy, nx, ny, qe, -0.25f * dist, MathF.Sin(q * 12f) * unit * 0.06f);
                sx = bx; sy = by;
            }
            // Cristais crescendo em volta da alma (ficam no alvo, derretem depois que ela sai).
            float shardA = carried ? Math.Max(0f, 1f - (pp - 0.60f) / 0.30f) : 1f;
            for (int k = 0; k < 8 && IceShard.Length > 0; k++)
            {
                float fk = Math.Clamp((pp - Hash(k * 11) * 0.12f) / 0.25f, 0f, 1f); fk = 1f - (1f - fk) * (1f - fk);   // cada cristal no seu tempo
                float an = k / 8f * MathF.Tau + 0.3f, ln = unit * (0.55f + 0.30f * Hash(k * 3)) * fk;
                float cx = fx + MathF.Cos(an) * ln * 0.55f, cy2 = fy + MathF.Sin(an) * ln * 0.55f;
                o.Add(new Spr(IceShard[k % IceShard.Length], cx, cy2, unit * 0.26f * fk, ln, an * 57.3f - 90f, shardA));
            }
            if (FrostRing >= 0 && pp < 0.6f) { float r = unit * (0.4f + 1.4f * frz); o.Add(new Spr(FrostRing, fx, fy, r, r, t * 20f, (1f - frz * 0.6f))); }
            // Alma congelada: brilho azul com um núcleo branco, pulsando.
            float pul = 0.9f + 0.1f * MathF.Sin(t * 7f);
            if (Halo >= 0) o.Add(new Spr(Halo, sx, sy, unit * 1.4f * pul * frz, unit * 0.9f * pul * frz, 0, frz));
            if (IceShard.Length > 0) o.Add(new Spr(IceShard[0], sx, sy, unit * 0.34f * frz, unit * 0.46f * frz, t * 120f, frz));
            // Morcego: vai da joia até o alvo (0.15 a 0.60), depois volta carregando a alma (alma pendurada embaixo).
            float bq; float bxp, byp; bool back;
            if (pp < 0.15f) return;
            if (!carried) { bq = (pp - 0.15f) / 0.45f; var (x, y) = Bez(tx, ty, -dx, -dy, -nx, -ny, bq * bq * (3f - 2f * bq), 0.3f * dist, 0f); bxp = x; byp = y; back = false; }
            else { bxp = sx; byp = sy + unit * 0.45f; back = true; }
            float flap = 0.5f + 0.5f * MathF.Sin(t * 8f);
            int fi = Math.Clamp((int)MathF.Round((0.35f + 0.65f * flap) * (CBat.Length - 1)), 0, CBat.Length - 1);
            float bs = unit * 1.35f;
            if (Halo >= 0) o.Add(new Spr(Halo, bxp, byp, bs * 1.1f, bs * 0.8f, 0, 0.55f * Math.Min(1f, (pp - 0.15f) * 8f)));
            float face = (back ? (dx < 0 ? 1f : -1f) : (dx < 0 ? -1f : 1f));
            o.Add(new Spr(CBat[fi], bxp, byp, bs * face, bs, 0, Math.Min(1f, (pp - 0.15f) * 8f)));
            if (Particle >= 0) for (int k = 0; k < 4; k++) { float u = (t * 1.5f + k * 0.25f) % 1f; o.Add(new Spr(Particle, bxp - (back ? dx : -dx) / dist * unit * 0.6f * u, byp + (Hash(k) - 0.5f) * unit * 0.3f, unit * 0.1f * (1f - u), unit * 0.1f * (1f - u), 0, 1f - u)); }
            return;
        }
        if (Kind == GemArt.Tempestade && GlobeShell >= 0 && Lightning.Length > 0)
        {
            p /= StormSlow;
            // O alvo carrega (faíscas em volta), e o raio é puxado dele: nas Lendárias cai nos para-raios das
            // asas e corre por elas até a joia; nas outras, salta em arcos direto no raio de citrino.
            int fr = (int)(t * 22f);
            float chg = Math.Clamp(p / 0.25f, 0f, 1f);
            if (p < 0.40f)
            {
                for (int k = 0; k < 3; k++)
                {
                    float an = Hash(fr * 7 + k) * MathF.Tau, l = unit * (0.30f + 0.35f * chg);
                    Strike(fx, fy, fx + MathF.Cos(an) * l, fy + MathF.Sin(an) * l, unit * 0.22f, fr + k, 1f - Math.Max(0f, (p - 0.3f) / 0.1f), o);
                }
                if (Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * (0.6f + 0.8f * chg), unit * (0.6f + 0.8f * chg), 0, chg));
            }
            if (p < 0.25f) return;
            float A0 = KillArriveT / StormSlow;
            float qAll = Math.Clamp((p - 0.25f) / (A0 - 0.25f), 0f, 1f);
            float fade = p > A0 ? Math.Max(0f, 1f - (p - A0) / 0.3f) : 1f;
            bool wings = _lv >= Lendaria && WingL3.Length > 0;
            if (EnergyOrb && !wings && KillBeamTex >= 0)
            {
                // Feixe de energia caindo no pulsar: sai devagar e acelera (como quem cai), o rastro estica com a
                // velocidade; dois feixes finos acompanham um pouco atrás.
                float ddx = tx - fx, ddy = ty - fy;
                float bang = MathF.Atan2(ddy, ddx) * 180f / MathF.PI - 90f;
                for (int b = 0; b < 3; b++)
                {
                    float qb = Math.Clamp((qAll - b * 0.07f) / (1f - b * 0.07f), 0f, 1f);
                    if (qb <= 0f) continue;
                    float u = MathF.Pow(qb, 2.4f);                         // queda: acelera até o impacto
                    float tail = Math.Min(u, 0.12f + 0.55f * qb * qb);    // rastro mais longo quanto mais rápido
                    float sideOff = (b == 0 ? 0f : (b == 1 ? -1f : 1f)) * unit * 0.10f * (1f - u);
                    float hx = fx + ddx * u + nx * sideOff, hy = fy + ddy * u + ny * sideOff;
                    float sx = fx + ddx * (u - tail) + nx * sideOff, sy = fy + ddy * (u - tail) + ny * sideOff;
                    float bl = MathF.Sqrt((hx - sx) * (hx - sx) + (hy - sy) * (hy - sy)) + unit * 0.25f;
                    float bw = unit * (b == 0 ? 1.0f : 0.45f);
                    float ba = fade * (b == 0 ? 1f : 0.7f);
                    o.Add(new Spr(KillBeamTex, (hx + sx) * 0.5f, (hy + sy) * 0.5f, bw, bl, bang, ba));
                    if (b == 0)
                    {
                        if (Halo >= 0) o.Add(new Spr(Halo, hx, hy, unit * 1.1f, unit * 1.1f, 0, ba));
                        // faíscas estalando na cabeça do feixe
                        for (int k = 0; k < 2; k++)
                        {
                            float an = Hash(fr * 5 + k) * MathF.Tau, l = unit * 0.25f;
                            Strike(hx, hy, hx + MathF.Cos(an) * l, hy + MathF.Sin(an) * l, unit * 0.12f, fr + k, ba, o);
                        }
                    }
                }
                return;
            }
            int nb = wings ? 2 : 3;
            for (int b = 0; b < nb; b++)
            {
                float q = Math.Clamp((qAll - Stagger(b, 0.12f)) / Pace(b) * 1.15f, 0f, 1f);   // cada raio no seu tempo
                if (q <= 0f) continue;
                float ex, ey;
                if (wings)
                {
                    int sd = b == 0 ? -1 : 1;
                    var (wx, wy) = WingTip(sd, 3, 0.8f);
                    ex = tx + (sd * 0.22f + wx) * unit; ey = ty + (0.12f + wy) * unit;
                }
                else { ex = tx; ey = ty; }
                // Raio em 3 saltos (zigue-zague com pontos de quebra que mudam a cada quadro).
                float px0 = fx, py0 = fy;
                int seg = 3;
                for (int i = 1; i <= seg; i++)
                {
                    float u = i / (float)seg * Math.Min(1f, q * 2.2f);
                    float side = (Hash(fr * 3 + b * 11 + i) - 0.5f) * 0.35f * (i < seg ? 1f : 0f) + (b - (nb - 1) * 0.5f) * 0.18f * MathF.Sin(MathF.PI * u);
                    float x = fx + (ex - fx) * u + nx * side * dist, y = fy + (ey - fy) * u + ny * side * dist;
                    Strike(px0, py0, x, y, unit * 0.45f, fr + b * 5 + i, fade, o);
                    px0 = x; py0 = y;
                }
                if (q * 2.2f >= 1f && Halo >= 0) o.Add(new Spr(Halo, ex, ey, unit * 0.7f, unit * 0.7f, 0, fade));
                // Nas asas: a energia corre pelo osso até o ombro e salta para a joia.
                if (wings && q > 0.45f)
                {
                    int sd = b == 0 ? -1 : 1;
                    float sx2 = tx + sd * 0.22f * unit, sy2 = ty + 0.12f * unit;
                    float r = Math.Clamp((q - 0.45f) / 0.35f, 0f, 1f);
                    if (Halo >= 0) o.Add(new Spr(Halo, ex + (sx2 - ex) * r, ey + (sy2 - ey) * r, unit * 0.45f, unit * 0.45f, 0, fade));
                    if (r >= 1f) Strike(sx2, sy2, tx, ty, unit * 0.3f, fr + 9, fade, o);
                }
            }
            return;
        }
        if (Kind == GemArt.Tempestade && Lightning.Length > 0)
        {
            if (p > 0.55f) return;
            float a = p < 0.08f ? p / 0.08f : 1f - (p - 0.08f) / 0.47f;
            int fr = (int)(t * 20f);
            float ang = MathF.Atan2(dy, dx) * 180f / MathF.PI - 90f;
            o.Add(new Spr(Lightning[fr % Lightning.Length], (fx + tx) * 0.5f, (fy + ty) * 0.5f, unit * 0.9f, dist, ang, a));
            o.Add(new Spr(Lightning[(fr + 2) % Lightning.Length], (fx + tx) * 0.5f + nx * unit * 0.2f, (fy + ty) * 0.5f + ny * unit * 0.2f, unit * 0.6f, dist, ang, a * 0.6f));
            if (Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * 1.2f, unit * 1.2f, 0, a * 0.8f));
            return;
        }
        if (KillGrab)
        {
            // Simbionte (estilo Venom): tentáculos de gosma brilhante saem da joia ondulando, se enroscam no
            // alvo com filetes finos, arrancam a essência corrompida e voltam esticando fios de gosma.
            const float S = 1.7f;                 // mais lento: tudo abaixo está em tempo normalizado (q)
            float q = p / S;
            const int NT = 4, SEG = 22;
            float qAll = q;
            void Seg(int tex, float x0, float y0, float x1, float y1, float w, float a)
            {
                float l = MathF.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                float an = MathF.Atan2(y1 - y0, x1 - x0) * 180f / MathF.PI - 90f;
                o.Add(new Spr(tex, (x0 + x1) * 0.5f, (y0 + y1) * 0.5f, w, l * 1.35f + w * 0.3f, an, a));
            }
            for (int k = 0; k < NT; k++)
            {
                // Cada tentáculo no seu tempo: um chega antes, outros juntos, outro atrasado.
                q = qAll - GrabDelay[k];
                if (q <= 0f) continue;
                float reach = q < 0.38f ? 1f - Sq(1f - q / 0.38f) : 1f;
                float ext = q < 0.50f ? reach : Math.Max(0f, 1f - Sq((q - 0.50f) / 0.42f));
                bool back = q >= 0.50f;
                float grip = Math.Clamp((q - 0.34f) / 0.16f, 0f, 1f);
                float side = (k - 1.5f) * 0.58f + (Hash(k * 7) - 0.5f) * 0.15f;
                float thick = 0.85f + 0.35f * Hash(k * 13);
                float ph = k * 1.9f;
                float px0 = 0, py0 = 0, tipX = tx, tipY = ty, tnx = 0, tny = 0;
                if (ext <= 0.02f) continue;
                for (int i = 0; i <= SEG; i++)
                {
                    float along = i / (float)SEG;                     // 0 base .. 1 ponta
                    float u = along * ext;
                    float m = 1f - u;
                    // Cada tentáculo sai de um ponto da joia e agarra um ponto diferente do alvo: ficam separados.
                    // Raiz na borda da pedra, do lado do alvo.
                    float ax = tx - dx / dist * unit * 0.42f + nx * side * unit * 0.22f, ay = ty - dy / dist * unit * 0.42f + ny * side * unit * 0.22f;
                    float bx0 = fx + nx * side * unit * 0.55f, by0 = fy + ny * side * unit * 0.55f;
                    float c1x = ax + nx * side * dist * 0.30f - dx * 0.10f, c1y = ay + ny * side * dist * 0.30f - dy * 0.10f;
                    float c2x = bx0 + nx * side * dist * 0.12f + dx * 0.12f, c2y = by0 + ny * side * dist * 0.12f + dy * 0.12f;
                    float x = m * m * m * ax + 3 * m * m * u * c1x + 3 * m * u * u * c2x + u * u * u * bx0;
                    float y = m * m * m * ay + 3 * m * m * u * c1y + 3 * m * u * u * c2y + u * u * u * by0;
                    // Ondas que correm pelo tentáculo (duas frequências) + balanço lento: movimento líquido.
                    float env = MathF.Sin(MathF.PI * Math.Min(1f, along)) * (0.6f + 0.4f * along);
                    float wav = MathF.Sin(along * 9f - t * 5.5f + ph) * 0.65f + MathF.Sin(along * 17f - t * 9f + ph * 1.7f) * 0.25f
                              + (GemArt.SmoothNoise(along * 4f + t * 1.2f, k + 30) - 0.5f) * 0.8f;
                    float wr = wav * env * unit * (0.20f + 0.12f * (1f - grip));
                    x += nx * wr; y += ny * wr;
                    if (i > 0)
                    {
                        // Afina até a ponta, com "pulsos" de gosma descendo pelo tentáculo.
                        float bulge = 1f + 0.25f * MathF.Pow(Math.Max(0f, MathF.Sin(along * 6f - t * 7f + ph)), 3f);
                        float w = unit * thick * (0.42f - 0.30f * along) * bulge;
                        Seg(KillGrabHi, px0, py0, x, y, w, Math.Min(1f, ext * 5f));   // tubo com brilho molhado
                        float lx = x - px0, ly = y - py0, ll = MathF.Max(1e-4f, MathF.Sqrt(lx * lx + ly * ly));
                        tnx = -ly / ll; tny = lx / ll;
                    }
                    if (i == 0) o.Add(new Spr(KillCap, x, y, unit * 0.34f * thick, unit * 0.28f * thick, t * 30f + k * 70f, Math.Min(1f, ext * 5f)));   // poça de gosma onde brota da pedra
                    px0 = x; py0 = y; tipX = x; tipY = y;
                }
                // Filetes finos que saem perto da ponta e se enroscam no alvo (mais fortes quando agarra).
                float fil = (back ? Math.Max(0f, 1f - (q - 0.50f) / 0.15f) : grip) * Math.Min(1f, ext * 3f);
                if (fil > 0.02f)
                    for (int b = 0; b < 3; b++)
                    {
                        float sgn = b == 1 ? 0f : (b == 0 ? -1f : 1f);
                        float bx = tipX, by = tipY;
                        for (int i = 1; i <= 5; i++)
                        {
                            float a2 = i / 5f;
                            float curl = sgn * a2 * a2 * 2.2f + MathF.Sin(t * 6f + b * 2f + a2 * 5f) * 0.35f;
                            float cx = tipX + ((fx - tipX) * 0.25f + tnx * sgn * 0.5f * unit * MathF.Sin(a2 * MathF.PI)) * a2 * 1.6f;
                            float cy = tipY + ((fy - tipY) * 0.25f + tny * sgn * 0.5f * unit * MathF.Sin(a2 * MathF.PI)) * a2 * 1.6f;
                            cx += MathF.Cos(curl * 3f + t * 4f) * unit * 0.08f * a2; cy += MathF.Sin(curl * 3f + t * 4f) * unit * 0.08f * a2;
                            Seg(KillGrabHi, bx, by, cx, cy, unit * (0.075f - 0.05f * a2), fil);
                            bx = cx; by = cy;
                        }
                    }
                // Na volta: a essência arrancada vem presa na ponta, com um fio de gosma esticando até o alvo.
                if (back && GooBlob >= 0)
                {
                    float bs = unit * (0.40f + 0.06f * MathF.Sin(t * 9f + k));
                    o.Add(new Spr(GooBlob, tipX, tipY, bs * 1.1f, bs * 1.25f, t * 70f + k * 60f, 1f));
                    if (Halo >= 0) o.Add(new Spr(Halo, tipX, tipY, bs * 2.0f, bs * 2.0f, 0, 0.45f));
                    float str = Math.Max(0f, 1f - (q - 0.50f) / 0.18f);
                    if (str > 0f)
                    {
                        float sx = tipX, sy = tipY;
                        for (int i = 1; i <= 5; i++)
                        {
                            float a2 = i / 5f, sag = MathF.Sin(a2 * MathF.PI) * unit * 0.25f * (1f - str);
                            float cx = tipX + (fx - tipX) * a2 + nx * sag, cy = tipY + (fy - tipY) * a2 - unit * 0.1f * MathF.Sin(a2 * MathF.PI) + ny * sag;
                            Seg(KillGrabHi, sx, sy, cx, cy, unit * (0.06f + 0.05f * MathF.Abs(a2 - 0.5f)) * str, str);
                            sx = cx; sy = cy;
                        }
                    }
                }
            }
            // A essência sendo arrancada do alvo: pulsa e encolhe enquanto os tentáculos apertam.
            q = qAll;
            float ep = Math.Clamp((q - 0.30f) / 0.40f, 0f, 1f);
            if (ep > 0f && ep < 1f && GooBlob >= 0)
            {
                float es = unit * (0.55f - 0.35f * ep) * (1f + 0.12f * MathF.Sin(t * 14f));
                o.Add(new Spr(GooBlob, fx, fy, es, es * 1.15f, t * 40f, 1f - ep * 0.6f));
                if (Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * 1.4f, unit * 1.4f, 0, (1f - ep) * 0.55f));
            }
            return;
        }
        if (Kind == GemArt.Luz) { if (RibbonTex >= 0) ReverseNova(p, t, fx, fy, tx, ty, dx, dy, nx, ny, dist, unit, o); return; }   // Luz: supernova invertida
        if (KillStreak >= 0)
        {
            // Transfusão: fitas finas de sangue explodem do alvo abrindo em leque, fazem um arco largo
            // e chicoteiam até a joia, onde o sangue espirra em névoa e é absorvido.
            bool blood = Kind == GemArt.Sangue;
            if (blood) p /= BloodSlow;                                                // mais lento: dá para ver o sangue sendo drenado
            const int NR = 7;
            for (int r = 0; r < NR; r++)
            {
                float side = (r - (NR - 1) * 0.5f) / ((NR - 1) * 0.5f);               // -1 .. 1
                side = side * (0.75f + 0.35f * Hash(r * 13)) + (Hash(r * 7) - 0.5f) * 0.25f;
                float delay = Hash(r * 5) * (blood ? 0.16f : 0.08f);
                float pr = p - delay;
                float dur = blood ? 0.62f * (0.8f + 0.45f * Hash(r * 17)) : 0.62f;     // cada fita num ritmo
                float head = Math.Clamp(pr / dur, 0f, 1f), tail = Math.Clamp((pr - (blood ? 0.24f : 0.16f)) / dur, 0f, 1f);
                head = 1f - (1f - head) * (1f - head); tail = tail * tail * (3f - 2f * tail);
                if (head <= 0.001f || tail >= 0.999f) continue;
                // Bézier cúbica: sai do alvo para o lado (leque), faz o arco e entra na joia.
                bool prism = Kind == GemArt.Luz;
                float spread = prism ? 0.06f : 0.75f, spread2 = prism ? 0.02f : 0.22f;
                float c1x = fx + nx * side * dist * spread + dx * 0.10f, c1y = fy + ny * side * dist * spread + dy * 0.10f;
                float c2x = tx + nx * side * dist * spread2 - dx * 0.20f, c2y = ty + ny * side * dist * spread2 - dy * 0.20f;
                const int SEG = 22;
                float lx = 0, ly = 0;
                for (int i = 0; i <= SEG; i++)
                {
                    float u = i / (float)SEG, sp = tail + (head - tail) * u, m = 1f - sp;
                    float x = m * m * m * fx + 3 * m * m * sp * c1x + 3 * m * sp * sp * c2x + sp * sp * sp * tx;
                    float y = m * m * m * fy + 3 * m * m * sp * c1y + 3 * m * sp * sp * c2y + sp * sp * sp * ty;
                    float wig = prism
                        ? MathF.Sin(sp * 7f - t * 9f + r * MathF.Tau / 7f) * unit * (0.16f + 0.08f * Hash(r)) * MathF.Sin(MathF.PI * sp)    // fios trançando em volta uns dos outros
                        : MathF.Sin(sp * 14f - t * 18f + r) * unit * 0.05f * (1f - sp);
                    x += nx * wig; y += ny * wig;
                    if (i > 0)
                    {
                        float taper = MathF.Pow(MathF.Max(0f, MathF.Sin(MathF.PI * u)), 0.6f);
                        float w = unit * (0.05f + 0.06f * Hash(r * 3)) * (0.35f + 0.65f * taper) * (1.2f - 0.4f * sp);
                        // Fluxo irregular: bolsões grossos e trechos quase secos correndo pela fita.
                        if (blood) w *= 0.45f + 2.2f * MathF.Pow(GemArt.SmoothNoise(sp * 5f - t * 2.6f + r * 3.1f, r + 50), 1.6f);
                        float sx = x - lx, sy = y - ly, len = MathF.Sqrt(sx * sx + sy * sy);
                        o.Add(new Spr(prism && (r & 1) == 1 && KillStreak2 >= 0 ? KillStreak2 : KillStreak, (x + lx) * 0.5f, (y + ly) * 0.5f, w * (prism ? 3.0f : 2.2f), len * 1.25f + w, MathF.Atan2(-sx, sy) * 180f / MathF.PI, Math.Min(1f, 0.35f + taper)));
                    }
                    lx = x; ly = y;
                }
            }
            // Gotas grossas (coágulos) escorrendo pelas fitas em velocidades diferentes.
            if (blood && KillCap >= 0)
                for (int r = 0; r < NR; r += 2)
                {
                    float side = (r - (NR - 1) * 0.5f) / ((NR - 1) * 0.5f);
                    side = side * (0.75f + 0.35f * Hash(r * 13)) + (Hash(r * 7) - 0.5f) * 0.25f;
                    float pr = p - Hash(r * 5) * 0.16f, dur = 0.62f * (0.8f + 0.45f * Hash(r * 17));
                    float head = Math.Clamp(pr / dur, 0f, 1f), tail = Math.Clamp((pr - 0.24f) / dur, 0f, 1f);
                    head = 1f - (1f - head) * (1f - head); tail = tail * tail * (3f - 2f * tail);
                    if (head - tail < 0.05f) continue;
                    float c1x = fx + nx * side * dist * 0.75f + dx * 0.10f, c1y = fy + ny * side * dist * 0.75f + dy * 0.10f;
                    float c2x = tx + nx * side * dist * 0.22f - dx * 0.20f, c2y = ty + ny * side * dist * 0.22f - dy * 0.20f;
                    for (int c = 0; c < 2; c++)
                    {
                        float sp = tail + (head - tail) * ((t * (0.7f + 0.5f * Hash(r * 3 + c)) + Hash(r * 9 + c)) % 1f), m = 1f - sp;
                        float x = m * m * m * fx + 3 * m * m * sp * c1x + 3 * m * sp * sp * c2x + sp * sp * sp * tx;
                        float y = m * m * m * fy + 3 * m * m * sp * c1y + 3 * m * sp * sp * c2y + sp * sp * sp * ty;
                        float sz = unit * (0.10f + 0.07f * Hash(r * 5 + c));
                        o.Add(new Spr(KillCap, x, y, sz, sz * 1.25f, t * 60f + r * 40f, 1f));
                    }
                }
            // Jorro no alvo (logo que as fitas saem).
            if (p < 0.35f)
            {
                float q = p / 0.35f;
                if (Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * (0.7f + 1.2f * q), unit * (0.7f + 1.2f * q), 0, (1f - q) * 0.8f));
                for (int k = 0; k < 8; k++)
                {
                    float an = k / 8f * MathF.Tau + Hash(k) * 0.6f, rr = unit * (0.15f + 0.6f * q) * (0.6f + 0.6f * Hash(k * 3));
                    float sz = unit * 0.12f * (1f - q);
                    o.Add(new Spr(KillCap >= 0 ? KillCap : Particle, fx + MathF.Cos(an) * rr, fy + MathF.Sin(an) * rr - q * q * unit * 0.4f, sz * (KillCap >= 0 ? 1f : 2f), sz * (KillCap >= 0 ? 1.2f : 2f), 0, 1f - q));
                }
            }
            // Espirro de sangue na joia quando as fitas chegam.
            float ap = (p - 0.55f) / 0.35f;
            if (ap > 0f && ap < 1f)
            {

                for (int k = 0; k < 12; k++)
                {
                    float an = k / 12f * MathF.Tau + Hash(k * 11) * 0.5f, rr = unit * (0.55f + 0.55f * MathF.Sqrt(ap)) * (0.8f + 0.4f * Hash(k * 5));
                    float sz = unit * (0.10f + 0.10f * Hash(k)) * (1f - ap * 0.6f);
                    o.Add(new Spr(KillCap >= 0 ? KillCap : Particle, tx + MathF.Cos(an) * rr, ty + MathF.Sin(an) * rr, sz * (KillCap >= 0 ? 1f : 2f), sz * (KillCap >= 0 ? 1.3f : 2f), KillCap >= 0 ? an * 57.3f + 90f : 0f, (1f - ap)));
                }
            }
            return;
        }
        if (KillCap >= 0)
        {
            // Líquido de verdade: um fio principal de bolhas que se fundem, engrossando e afinando sem regra
            // (bolsões correndo por ele), e dois fios finos que se soltam pelos lados e voltam a se juntar.
            float head = Math.Clamp(p / KillArrive, 0f, 1f), tail = Math.Clamp((p - 0.42f) / (KillArrive + 0.13f), 0f, 1f);
            if (tail >= 0.999f) return;
            float arc = 0.20f * dist, len01 = head - tail;
            float aAll = Math.Min(1f, len01 * 5f);
            float hx = 0, hy = 0, hrot = 0;
            for (int strand = 0; strand < 3; strand++)
            {
                int nb = strand == 0 ? 56 : 70;
                float sideK = strand == 0 ? 0f : (strand == 1 ? 1f : -1f);
                for (int i = 0; i < nb; i++)
                {
                    float u = (i + 0.5f) / nb;
                    float q = tail + len01 * u;
                    // Fios laterais: só no meio, afastando e voltando.
                    float sep = sideK * MathF.Pow(MathF.Sin(MathF.PI * u), 2f) * unit * (0.30f + 0.25f * GemArt.SmoothNoise(t * 1.5f + strand * 7f, strand));
                    float n1 = GemArt.SmoothNoise(u * 7f - t * 5f + strand * 3f, 11 + strand) - 0.5f;
                    float n2 = GemArt.SmoothNoise(u * 13f - t * 8f, 23 + strand) - 0.5f;
                    float wob = (n1 * 0.22f + MathF.Sin(q * 10f - t * 7f) * 0.05f) * unit * (1f - q * 0.7f) + sep;
                    var (x, y) = Bez(fx, fy, dx, dy, nx, ny, q, arc, wob);
                    var (x2, y2) = Bez(fx, fy, dx, dy, nx, ny, Math.Min(1f, q + 0.01f), arc, wob);
                    float rot = MathF.Atan2(-(x2 - x), y2 - y) * 180f / MathF.PI;
                    // Espessura irregular: bolsões que correm pelo fio, mais grosso perto da frente.
                    float bulge = MathF.Max(0f, MathF.Sin(u * 9f - t * 11f + strand)) * 0.6f;
                    float th = strand == 0 ? (0.10f + 0.16f * u) : 0.11f * (0.35f + 0.65f * MathF.Sin(MathF.PI * u));
                    float w = unit * th * (0.6f + 1.1f * (n2 + 0.5f) + bulge) * (1f - 0.30f * q);
                    o.Add(new Spr(KillCap, x, y, w, w * (1.3f + 0.5f * bulge), rot, aAll));
                    if (strand == 0 && i == nb - 1) { hx = x; hy = y; hrot = rot; }
                }
            }
            // Cabeça: gota grande e trêmula.
            if (head < 1f)
            {
                float hs = unit * (0.38f + 0.06f * MathF.Sin(t * 17f));
                o.Add(new Spr(KillCap, hx, hy, hs, hs * 1.25f, hrot, 1f));
            }
            // Gotas que se soltam e caem pelo caminho.
            for (int k = 0; k < 9; k++)
            {
                float q0 = (k + 0.5f) / 9f, born = q0 * KillArrive, age = p - born;
                if (age < 0f || age > 0.5f) continue;
                var (bx, by) = Bez(fx, fy, dx, dy, nx, ny, q0, arc, 0f);
                float side = Hash(k * 9) - 0.5f;
                float gx2 = bx + nx * side * unit * 1.1f * age / 0.5f, gy2 = by + ny * side * unit * 1.1f * age / 0.5f - age * age * unit * 1.6f;
                float sz = unit * (0.08f + 0.07f * Hash(k)) * (1f - age / 0.5f);
                o.Add(new Spr(KillCap, gx2, gy2, sz, sz * 1.2f, 0, 1f - age / 0.5f));
            }
            if (p < 0.4f && Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * (0.8f + p * 2f), unit * (0.8f + p * 2f), 0, (1f - p / 0.4f) * 0.6f));
            return;
        }
        if (Kind == GemArt.Caos && EnergyOrb && RibbonTex >= 0)
        {
            Spaghetti(p, t, fx, fy, tx, ty, dx, dy, nx, ny, dist, unit, o);
            return;
        }
        float arcK = (Kind == GemArt.Caos ? 0.38f : Kind == GemArt.Gelo ? 0.30f : 0.18f) * dist;
        int n = Kind == GemArt.Caos && KillRunes.Length > 0 ? KillRunes.Length : KillN;
        for (int k = 0; k < n; k++)
        {
            float q = Kind == GemArt.Caos ? (p / ChaosSlow - Stagger(k)) / (KillArrive * Pace(k)) : (p - k * 0.035f) / KillArrive;
            if (q <= 0f || q >= 1f) continue;
            float side = (k % 2 == 0 ? 1f : -1f) * (0.4f + 0.6f * Hash(k * 7));
            if (Kind == GemArt.Caos) side = 0.6f + 0.6f * Hash(k * 5);   // espiral num sentido só, raios diferentes
            float wob = MathF.Sin(q * 9f + k) * unit * 0.08f * (1f - q);
            var (x, y) = Bez(fx, fy, dx, dy, nx, ny, q, arcK * side, wob);
            var (x2, y2) = Bez(fx, fy, dx, dy, nx, ny, Math.Min(1f, q + 0.02f), arcK * side, wob);
            float rot = MathF.Atan2(-(x2 - x), y2 - y) * 180f / MathF.PI + 180f;
            float sz = unit * (0.24f + 0.14f * Hash(k * 3)) * (1f - 0.40f * q);
            float a = Math.Min(1f, q * 6f) * (q > 0.9f ? (1f - q) / 0.1f : 1f);
            if (Kind == GemArt.Gelo) rot = t * 300f + k * 40f;
            if (Kind == GemArt.Caos) { rot = 12f * MathF.Sin(t * 3f + k); sz = unit * 0.36f * (1f - 0.35f * q); }
            if (Kind == GemArt.Luz && HolyFlame.Length > 0) { rot = 0f; sz *= 1.8f; }   // chamas sempre para cima
            o.Add(new Spr(KillTex(k + (int)(t * 12f) * (Kind == GemArt.Luz ? 1 : 0)), x, y, sz, sz * (Kind == GemArt.Luz ? 1.4f : 1f), rot, a));
            if (Kind == GemArt.Caos && Halo >= 0) o.Add(new Spr(Halo, x, y, sz * 1.5f, sz * 1.5f, 0, a * 0.35f));
        }
        if (p < 0.4f && Halo >= 0) o.Add(new Spr(Halo, fx, fy, unit * (0.8f + p * 2f), unit * (0.8f + p * 2f), 0, (1f - p / 0.4f) * 0.7f));
    }

    /// <summary>A joia absorvendo o abate, do jeito de cada elemento.</summary>
    void KillAbsorb(float a, float t, float gx, float gy, float cy, List<Spr> o)
    {
        float L = KillAbsorbLen;
        if (a >= L) return;
        float q = a / L, f = 1f - q;
        float ring = 2.2f - 1.4f * MathF.Sqrt(q);
        if (Halo >= 0 && Kind != GemArt.Luz) o.Add(new Spr(Halo, gx, gy, 1.4f + 0.6f * f, 1.4f + 0.6f * f, 0, f * f * (Kind == GemArt.Sangue ? 0f : Kind == GemArt.Corrompida ? 0.35f : 1f)));
        switch (Kind)
        {
            case GemArt.Sangue:   // veias e poça acendem atrás da joia (ver Frame); aqui só o redemoinho
                // Redemoinho de sangue girando para dentro da pedra.
                if (KillCap >= 0 && q < 0.6f)
                    for (int k = 0; k < 10; k++)
                    {
                        float an = k / 10f * MathF.Tau + q * 9f, r = 0.55f * (1f - q / 0.6f) + 0.48f;
                        { float w = 0.12f + 0.10f * GemArt.SmoothNoise(t * 5f + k * 3f, k); o.Add(new Spr(KillCap, MathF.Cos(an) * r, 0.03f + MathF.Sin(an) * r, w, w * 1.7f * (1f - q * 0.5f), an * 57.3f, 1f - q / 0.6f)); }
                    }
                break;
            case GemArt.Corrompida:
                if (BallGlow.Length > 0) o.Add(new Spr(BallGlow[0], 0, 0, 1f, 1f, 0, f));
                if (KillCap >= 0 && q < 0.6f)
                    for (int k = 0; k < 10; k++)
                    {
                        float an = k / 10f * MathF.Tau - q * 8f, r = 0.55f * (1f - q / 0.6f) + 0.48f;
                        { float w = 0.13f + 0.10f * GemArt.SmoothNoise(t * 5f + k * 3f, k + 9); o.Add(new Spr(KillCap, MathF.Cos(an) * r, 0.03f + MathF.Sin(an) * r, w, w * 1.7f * (1f - q * 0.5f), an * 57.3f, 1f - q / 0.6f)); }
                    }
                break;
            case GemArt.Gelo:
                if (FrostRing >= 0) o.Add(new Spr(FrostRing, 0, 0.05f, ring, ring, t * 30f, f));
                if (IceCrack.Length > 0) o.Add(new Spr(IceCrack[((int)(t * 0.3f) % IceHits) * 3 + 2], 0, 0, 1, 1, 0, f));
                break;
            case GemArt.Caos when EnergyOrb && LensTex >= 0:
            {
                // A fita some no centro: o anel de luz pisca e uma onda de lente gravitacional se fecha no buraco
                // (duas, defasadas), em vez de se abrir — tudo é puxado para dentro.
                for (int k = 0; k < 2; k++)
                {
                    float qk = Math.Clamp((q - k * 0.2f) / 0.75f, 0f, 1f); if (qk <= 0f || qk >= 1f) continue;
                    float sz = 2.4f - 1.9f * qk * qk;
                    o.Add(new Spr(LensTex, gx, gy, sz, sz, k * 70f - qk * 120f, MathF.Sin(qk * MathF.PI) * (k == 0 ? 0.75f : 0.45f)));
                }
                break;
            }
            case GemArt.Caos:
                if (ChaosCrackNet >= 0) o.Add(new Spr(ChaosCrackNet, 0, 0, 1, 1, 0, f));
                // As runas coletadas giram em volta da estrela, fechando o círculo, e somem nela.
                for (int k = 0; k < KillRunes.Length; k++)
                {
                    float an = k / (float)KillRunes.Length * MathF.Tau + t * (1.5f + 4f * q);
                    float r = 0.95f * (1f - q * q) + 0.05f;
                    float sz = 0.30f * (1f - 0.6f * q);
                    o.Add(new Spr(KillRunes[k], gx + MathF.Cos(an) * r, gy + MathF.Sin(an) * r, sz, sz, 0, Math.Min(1f, f * 1.6f)));
                }
                if (StarCore >= 0 && q > 0.7f) { float fl = (q - 0.7f) / 0.3f; o.Add(new Spr(StarCore, gx, gy, 0.6f + 1.4f * fl, 0.6f + 1.4f * fl, t * 60f, 1f - fl)); }
                if (Shock >= 0 && q > 0.75f) { float fl = (q - 0.75f) / 0.25f; o.Add(new Spr(Shock, gx, gy, 0.6f + 2f * fl, 0.6f + 2f * fl, 0, 1f - fl)); }
                break;
            case GemArt.Tempestade when EnergyOrb:
            {
                // O pulsar engole a carga: clarão no núcleo, e uma onda de choque limpa se abre (duas, defasadas).
                if (GemCoreFrames.Length > 0) o.Add(new Spr(GemCoreFrames[(int)(t * 20f) % GemCoreFrames.Length], gx, gy, 1.2f + 1.2f * f, 1.2f + 1.2f * f, 0, f * f));
                for (int k = 0; k < 2; k++)
                {
                    float qk = Math.Clamp((q - k * 0.18f) / 0.8f, 0f, 1f); if (qk <= 0f || qk >= 1f) continue;
                    float sz = 1.0f + 1.4f * (1f - Sq(1f - qk));
                    o.Add(new Spr(ERing, gx, gy, sz, sz, k * 90f + qk * 40f, Math.Min(1f, (1f - qk) * 1.4f) * (k == 0 ? 1f : 0.6f)));
                }
                break;
            }
            case GemArt.Tempestade:
                if (ERing >= 0) o.Add(new Spr(ERing, 0, 0.05f, ring, ring, t * 50f, f));
                if (BoltCore >= 0) o.Add(new Spr(BoltCore, gx, gy, 1f, 1f, 0, f));
                break;
            case GemArt.Luz:
            {
                // O buraco branco devolve o que engoliu: clarão no centro e dois anéis de luz se abrindo.
                if (Halo >= 0) o.Add(new Spr(Halo, gx, gy, 1.2f + 1.4f * f, 1.2f + 1.4f * f, 0, f * f));
                for (int k = 0; k < 2; k++)
                {
                    float qk = Math.Clamp((q - k * 0.18f) / 0.8f, 0f, 1f); if (qk <= 0f || qk >= 1f) continue;
                    float sz = 0.6f + 2.4f * (1f - Sq(1f - qk));
                    o.Add(new Spr(LensTex, gx, gy, sz, sz, k * 60f, (1f - qk) * (k == 0 ? 1f : 0.6f)));
                }
                break;
            }
        }
    }

    /// <summary>Ao ligar a Corrente: a gosma espirra em gotas para todos os lados e é puxada de volta para a bola.</summary>
    void GooSplash(float e, float t, int level, float gx, float gy, List<Spr> o)
    {
        int li = Math.Clamp(level, 0, 7);
        if (_prevE[li] < 0.02f && e >= 0.02f && t > _prevT[li]) _burstAt[li] = t;
        _prevT[li] = t; _prevE[li] = e;
        float p = (t - _burstAt[li]) / 1.5f;
        if (p < 0f || p > 1f || e < 0.01f) return;
        // Sai rápido, para no ar e volta acelerando (como elástico).
        float out1 = p < 0.35f ? 1f - Sq(1f - p / 0.35f) : p < 0.5f ? 1f : 1f - Sq((p - 0.5f) / 0.5f);
        for (int k = 0; k < 16; k++)
        {
            float a = k / 16f * MathF.Tau + Hash(k * 7) * 0.35f;
            float r = 0.42f + (0.55f + 0.45f * Hash(k * 3)) * out1;
            float x = MathF.Cos(a) * r, y = 0.03f + MathF.Sin(a) * r;
            bool back = p > 0.5f;
            float rot = (a * 57.3f) + (back ? 90f : -90f);        // ponta da gota para trás do movimento
            float st = 1f + 0.6f * (p < 0.35f || back ? 1f : 0f);  // estica em movimento
            float sz = (0.10f + 0.07f * Hash(k * 11)) * (0.6f + 0.4f * out1);
            o.Add(new Spr(GooBlob, x, y, sz, sz * st, rot, 1f));
            // Fio ligando a gota à bola (gosma elástica).
            if (out1 > 0.15f) Strand(GooStrand.Length > 0 ? GooStrand[3] : GooBlob, MathF.Cos(a) * 0.40f, 0.03f + MathF.Sin(a) * 0.40f, x, y, 0.05f * (1f - out1 * 0.6f), Math.Min(1f, out1 * 1.5f), o);
        }
    }

    /// <summary>Ao ligar a Corrente: clarão de sol — feixes de luz saindo em leque e girando, com um flash.</summary>
    void SunFlare(float e, float t, int level, float gx, float gy, List<Spr> o)
    {
        int li = Math.Clamp(level, 0, 7);
        if (_prevE[li] < 0.02f && e >= 0.02f && t > _prevT[li]) _burstAt[li] = t;
        _prevT[li] = t; _prevE[li] = e;
        float p = (t - _burstAt[li]) / 1.1f;
        if (p < 0f || p > 1f || e < 0.01f) return;
        float q = 1f - (1f - p) * (1f - p);
        o.Add(new Spr(Halo, gx, gy, 1.2f + 1.6f * q, 1.2f + 1.6f * q, 0, (1f - p) * (1f - p)));
        for (int k = 0; k < 12; k++)
        {
            float ang = k / 12f * 360f + 25f * q;
            float len = (0.9f + 0.9f * (k % 2 == 0 ? 1f : 0.6f)) * (0.3f + 0.7f * q);
            float rad = (ang + 90f) * MathF.PI / 180f;
            o.Add(new Spr(LuzBeam, gx + MathF.Cos(rad) * len * 0.5f, gy + MathF.Sin(rad) * len * 0.5f, 0.35f, len, ang, (1f - p) * 0.9f));
        }
    }

    /// <summary>
    /// Lendária da Luz: auréola de diamantes atrás da pedra, sempre presente. Encaixada gira devagar e brilha
    /// pouco; ativa acelera e cada diamante cintila.
    /// </summary>
    void DiamondHalo(float e, float t, float cy, List<Spr> o)
    {
        // A mandala de sempre fica de pé mesmo encaixada (mais fraca, girando devagar); ativa, o desenho
        // normal da Lendária assume. Diamantes pequenos cravados no anel externo, girando com ela.
        float rot = t * 6f;
        if (e < 0.999f) o.Add(new Spr(M4, 0, 0, 2.35f, 2.35f, rot, (1f - e) * 0.55f));
        const int N = 12;
        for (int k = 0; k < N; k++)
        {
            float a = (rot * MathF.PI / 180f) + k * MathF.Tau / N;
            float x = MathF.Cos(a) * 1.10f, y = cy * e + MathF.Sin(a) * 1.10f;
            float tw = 0.5f + 0.5f * MathF.Sin(t * 3f + k * 1.7f);
            float sz = 0.13f + 0.02f * tw * e;
            o.Add(new Spr(HaloGem, x, y, sz, sz, a * 57.3f, 0.75f + 0.25f * e));
            if (e > 0.01f && tw > 0.85f) o.Add(new Spr(Particle, x, y, 0.18f * (tw - 0.85f) / 0.15f, 0.18f * (tw - 0.85f) / 0.15f, 0, e));
        }
    }


    /// <summary>Ao ligar a Corrente: respingo de sangue — gotas 3D voando da pedra e caindo, e um anel vermelho se abrindo.</summary>
    void BloodBurst(float e, float t, int level, float gx, float gy, List<Spr> o)
    {
        int li = Math.Clamp(level, 0, 7);
        if (_prevE[li] < 0.02f && e >= 0.02f && t > _prevT[li]) _burstAt[li] = t;
        _prevT[li] = t; _prevE[li] = e;
        float p = (t - _burstAt[li]) / 1.2f;
        if (p < 0f || p > 1f || e < 0.01f) return;
        float q = 1f - (1f - p) * (1f - p);
        float rs = 0.9f + 1.6f * q;
        o.Add(new Spr(BloodRing, 0, 0.05f, rs, rs * 0.92f, 0, (1f - p) * 0.9f));
        for (int k = 0; k < 18; k++)
        {
            float a = Hash(k * 13) * MathF.PI * 0.9f + 0.05f * MathF.PI;          // mais para cima e para os lados
            float v = 1.1f + 0.9f * Hash(k * 7);
            float tt = p * 1.2f;
            float x = MathF.Cos(a) * v * tt * 0.9f, y = 0.05f + MathF.Sin(a) * v * tt - 1.6f * tt * tt;
            float vx = MathF.Cos(a) * v, vy = MathF.Sin(a) * v - 3.2f * tt;
            float rot = MathF.Atan2(-vx, -vy) * 180f / MathF.PI;                 // ponta da gota para trás do movimento
            float sz = (0.08f + 0.07f * Hash(k * 3)) * (1f - 0.3f * p);
            o.Add(new Spr(Particle, gx * 0f + x, y, sz * 0.8f, sz, rot, Math.Min(1f, (1f - p) * 1.8f)));
        }
    }

    void StormLegendBack(float e, float t, float cy, List<Spr> o)
    {
        switch (StormLegend)
        {
            case 1: RunePillars(e, t, cy, o); break;
            case 2: StormCloud(e, t, cy, o); break;
            case 3: OrbitCrystals(e, t, cy, false, o); break;
            case 4: LightningWings(e, t, cy, o); break;
            case 5: TechWings(e, t, cy, o); OrbitCrystals(e, t, cy, false, o); break;
            case 6: Binary(e, t, cy, false, o); break;
            default: TeslaCoils(e, t, cy, o); break;
        }
    }

    void StormLegendFront(float e, float t, float cy, List<Spr> o)
    {
        if (StormLegend == 6) Binary(e, t, cy, true, o);
        if (StormLegend == 3 || StormLegend == 5) OrbitCrystals(e, t, cy, true, o);
        if (StormLegend == 5) WingStrikes(e, t, cy, o);
    }

    /// <summary>Dois obeliscos de pedra com runas que acendem subindo; do topo salta um raio até o globo.</summary>
    void RunePillars(float e, float t, float cy, List<Spr> o)
    {
        var (c, _, _) = Storm(t, e);
        int fr = (int)MathF.Floor(t * 14f);
        for (int sd = -1; sd <= 1; sd += 2)
        {
            float px = sd * 0.92f, py = 0.05f;
            o.Add(new Spr(Pillar3D, px, py, 0.62f, 1.55f, 0, 1f));
            float up = t * (0.4f + 0.8f * e + 2f * c) + (sd > 0 ? 0.5f : 0f);
            for (int k = 0; k < 4; k++)
            {
                float ph = up - k * 0.22f; ph -= MathF.Floor(ph);
                float ga = MathF.Max(0f, 1f - ph * 2.0f);
                float a = (0.25f + 0.75f * e) * (0.25f + 0.75f * ga);
                o.Add(new Spr(PillarRunes[k], px, py - 0.42f + k * 0.26f, 0.17f, 0.17f, 0, a));
            }
            float tx = px, ty = py + 0.80f;
            if (e > 0.01f) Strike(tx, ty, sd * 0.40f, 0.25f, 0.18f + 0.08f * c, fr + (sd > 0 ? 7 : 0), e * (0.7f + 0.3f * MathF.Sin(t * 20f + sd)), o);
            else if (Hash(fr * 3 + sd) < 0.10f) Strike(tx, ty, tx + sd * 0.12f, ty + 0.15f, 0.08f, fr, 0.7f, o);
        }
    }

    /// <summary>Nuvem de tempestade 3D em cima da pedra, piscando por dentro; na descarga o raio cai dela na joia.</summary>
    void StormCloud(float e, float t, float cy, List<Spr> o)
    {
        var (c, st, cyc) = Storm(t, e);
        int fr = (int)MathF.Floor(t * 14f);
        float bob = 0.03f * MathF.Sin(t * 0.8f);
        float cx0 = 0.04f * MathF.Sin(t * 0.37f), cy0 = 1.02f + bob + 0.10f * e;
        o.Add(new Spr(Cloud3D, cx0, cy0, 1.9f, 1.9f, 0, 1f));
        // Clarões por dentro (mais com a carga), atrás da nuvem.
        for (int k = 0; k < 3; k++)
        {
            float u = t * (1.3f + 2f * c) + k * 0.37f; int cyc2 = (int)MathF.Floor(u); u -= cyc2;
            if (Hash(cyc2 * 7 + k) > 0.25f + 0.6f * c + 0.3f * e) continue;
            float fx = cx0 + (Hash(cyc2 * 11 + k) - 0.5f) * 1.0f, fy = cy0 + (Hash(cyc2 * 5 + k) - 0.5f) * 0.25f;
            float a = MathF.Sin(MathF.PI * u) * (u < 0.5f ? 1f : (0.6f + 0.4f * MathF.Sin(t * 60f)));
            o.Add(new Spr(CloudFlash, fx, fy, 0.7f, 0.5f, 0, Math.Min(1f, a)));
        }
        if (st >= 0f) Strike(cx0 + 0.1f, cy0 - 0.25f, 0.05f, 0.40f, 0.30f, fr, 1f - st, o);
        else if (e > 0.01f && Hash(fr * 13) < 0.08f + 0.2f * c) Strike(cx0 - 0.3f, cy0 - 0.2f, cx0 - 0.45f + Hash(fr) * 0.3f, cy0 - 0.65f, 0.14f, fr, 0.8f, o);
    }

    /// <summary>Quatro cristais de citrino orbitando a pedra, ligados por arcos elétricos que formam um anel.</summary>
    void OrbitCrystals(float e, float t, float cy, bool front, List<Spr> o)
    {
        int fr = (int)MathF.Floor(t * 14f);
        const int N = 4;
        Span<float> xs = stackalloc float[N], ys = stackalloc float[N], zs = stackalloc float[N];
        float spd = 0.25f + 0.55f * e;
        for (int k = 0; k < N; k++)
        {
            float a = t * spd + k * MathF.Tau / N;
            xs[k] = MathF.Cos(a) * 0.95f; zs[k] = MathF.Sin(a); ys[k] = cy + 0.08f - zs[k] * 0.22f + 0.05f * MathF.Sin(t * 1.7f + k);
        }
        // Arcos entre vizinhos (atrás quando os dois estão atrás).
        for (int k = 0; k < N; k++)
        {
            int j = (k + 1) % N;
            bool fr2 = zs[k] + zs[j] < 0f;
            if (fr2 != front) continue;
            float a = e > 0.01f ? e * (0.6f + 0.4f * MathF.Sin(t * 25f + k)) : (Hash(fr * 5 + k) < 0.08f ? 0.6f : 0f);
            if (a > 0f) Strike(xs[k], ys[k], xs[j], ys[j], 0.14f, fr + k, a, o);
        }
        for (int k = 0; k < N; k++)
        {
            if ((zs[k] < 0f) != front) continue;
            float sc = 0.34f * (0.85f - 0.15f * zs[k]);
            o.Add(new Spr(OrbitCrystal, xs[k], ys[k], sc, sc, 15f * MathF.Sin(t + k) + t * 30f * (0.2f + e), front ? 1f : 0.85f));
            if (e > 0.01f) o.Add(new Spr(CloudFlash, xs[k], ys[k], sc * 1.4f, sc * 1.4f, 0, e * 0.35f));
        }
    }

    // ───── Asas mecânicas para-raios (asa de anjo de metal) ─────
    const float WingScale = 2.0f;                                                 // tamanho do sprite: meia-largura = 1.0 no mundo
    internal const int WPoses = 24;

    /// <summary>
    /// Esqueleto da asa de morcego para uma abertura (0 fechada .. 1 aberta): [0] ombro, [1] cotovelo, [2] pulso,
    /// [3] ponta do polegar (para-raios), [4..7] pontas dos quatro dedos, [8] ponto do corpo onde a membrana prende.
    /// </summary>
    static V3[] BatWingBones(float open)
    {
        float D(float d) => d * MathF.PI / 180f;
        float a1 = D(25f + 35f * open), a2 = a1 - D(120f - 95f * open);
        var p0 = V3.Zero;
        var p1 = p0 + new V3(MathF.Cos(a1), MathF.Sin(a1), 0) * 0.30f;
        var p2 = p1 + new V3(MathF.Cos(a2), MathF.Sin(a2), 0) * 0.40f;
        var r = new V3[9];
        r[0] = p0; r[1] = p1; r[2] = p2;
        r[3] = p2 + new V3(MathF.Cos(a2 + D(80f)), MathF.Sin(a2 + D(80f)), 0) * 0.14f;
        float[] off = { 55f, 20f, -15f, -50f }, len = { 0.50f, 0.66f, 0.62f, 0.52f };
        float spread = 0.25f + 0.75f * open, lk = 0.55f + 0.45f * open;
        for (int f = 0; f < 4; f++)
        {
            float a = a2 + D(off[f] * spread - 40f * (1f - open));
            r[4 + f] = p2 + new V3(MathF.Cos(a), MathF.Sin(a), 0) * len[f] * lk;
        }
        r[8] = new V3(0.06f, -0.38f, 0f);
        return r;
    }

    /// <summary>Ponta do para-raios (k = 3 polegar, 4 primeiro dedo) no mundo, relativa ao ombro.</summary>
    static (float x, float y) WingTip(int side, int k, float open)
    {
        var p = BatWingBones(open)[k];
        var q = V3.Transform(p, System.Numerics.Matrix4x4.CreateRotationY(0.30f));
        float s = WingScale * 0.5f;   // fit 0.5: 1 unidade do mesh = metade da meia-largura do sprite
        return (side * q.X * s, q.Y * s);
    }

    float WingOpen(float e, float t)
    {
        // Encaixada: meio aberta, respirando; ativa: bate forte, de quase fechada a toda aberta.
        float ph = t * (1.2f + 1.5f * e);
        float flap = 0.5f + 0.5f * MathF.Sin(ph + 0.35f * MathF.Sin(ph));   // desce um pouco mais rápido que sobe, sem trancos
        return Clamp01(0.72f + 0.10f * (flap - 0.5f) + e * (-0.62f + 0.90f * flap));
    }

    /// <summary>Asas de metal atrás da pedra: abrem e batem; o sprite também gira no ombro para o bater ficar amplo.</summary>
    void TechWings(float e, float t, float cy, List<Spr> o)
    {
        float op = WingOpen(e, t);
        float fp = op * (WPoses - 1); int f0 = Math.Min(WPoses - 2, (int)fp); float fr = fp - f0;
        float sw = (op - 0.5f) * 40f;
        for (int sd = -1; sd <= 1; sd += 2)
        {
            // Duas poses vizinhas misturadas: movimento contínuo, sem degraus.
            var tex = sd < 0 ? WingL3 : WingR3;
            o.Add(new Spr(tex[f0], sd * 0.22f, cy + 0.12f, WingScale * 2f, WingScale * 2f, -sd * sw, 1f));
            o.Add(new Spr(tex[f0 + 1], sd * 0.22f, cy + 0.12f, WingScale * 2f, WingScale * 2f, -sd * sw, fr));
        }
    }

    /// <summary>Para-raios: raios caem do céu nas hastes; a energia corre pelo osso até o ombro e salta para o globo.</summary>
    void WingStrikes(float e, float t, float cy, List<Spr> o)
    {
        float op = WingOpen(e, t);
        float opq = op;
        float sw = (op - 0.5f) * 40f;
        for (int lane = 0; lane < 3; lane++)
        {
            float per = 1.3f + 0.5f * lane - 0.5f * e;
            float u = t / per + lane * 0.41f; int cyc = (int)MathF.Floor(u); u -= cyc;
            if (Hash(cyc * 7 + lane * 13) > (e > 0.01f ? 0.85f : 0.20f)) continue;
            int sd = Hash(cyc * 3 + lane) < 0.5f ? -1 : 1, k = Hash(cyc * 11 + lane * 5) < 0.6f ? 3 : 4;
            var (wx, wy) = WingTip(sd, k, opq);
            float rr = -sd * sw * MathF.PI / 180f, cr = MathF.Cos(rr), sr = MathF.Sin(rr);
            float rx = wx * cr - wy * sr, ry = wx * sr + wy * cr;
            float sx = sd * 0.22f, sy = cy + 0.12f;
            float tx = sx + rx, ty = sy + ry;
            int fr = (int)MathF.Floor(t * 20f) + lane * 5;
            float kk = Math.Max(0.6f, e);
            if (u < 0.18f)
            {
                float a = 1f - u / 0.18f;
                Strike(tx + (Hash(cyc + lane) - 0.5f) * 0.5f, ty + 0.9f, tx, ty, 0.24f, fr, kk * a, o);
                o.Add(new Spr(CloudFlash, tx, ty, 0.30f, 0.30f, 0, kk * a));
            }
            else if (u < 0.45f)
            {
                float q = (u - 0.18f) / 0.27f;
                o.Add(new Spr(CloudFlash, tx + (sx - tx) * q, ty + (sy - ty) * q, 0.22f, 0.22f, 0, kk));
            }
            else if (u < 0.58f && e > 0.01f)
            {
                float a = 1f - (u - 0.45f) / 0.13f;
                Strike(sx, sy, sd * 0.10f, 0.15f, 0.16f, fr + 3, e * a, o);
            }
        }
    }

    /// <summary>Asas de relâmpago saindo de trás da pedra: raios ramificados em leque, batendo e estalando.</summary>
    void LightningWings(float e, float t, float cy, List<Spr> o)
    {
        int fr = (int)MathF.Floor(t * 18f);
        float flap = MathF.Sin(t * (1.6f + 1.4f * e));
        float open = 0.35f + 0.65f * e;
        for (int sd = -1; sd <= 1; sd += 2)
        {
            float sx = sd * 0.28f, sy = cy + 0.25f;
            for (int k = 0; k < 6; k++)
            {
                float ang = (100f - k * 26f + 12f * flap) * open + (1f - open) * -60f;   // fechadas: caídas para baixo
                float rad = ang * MathF.PI / 180f;
                float len = (0.75f + 0.45f * MathF.Sin(k * 0.55f + 0.3f)) * (0.6f + 0.4f * open);
                float ex = sx + sd * MathF.Cos(rad) * len, ey = sy + MathF.Sin(rad) * len;
                float a = (0.45f + 0.55f * e) * (0.75f + 0.25f * Hash(fr * 3 + k + sd * 11));
                Strike(sx, sy, ex, ey, 0.20f - k * 0.015f, fr + k * 3 + (sd > 0 ? 17 : 0), a, o);
                // Membrana: arco ligando a ponta à próxima.
                if (k < 5)
                {
                    float rad2 = ((100f - (k + 1) * 26f + 12f * flap) * open + (1f - open) * -60f) * MathF.PI / 180f;
                    float len2 = (0.75f + 0.45f * MathF.Sin((k + 1) * 0.55f + 0.3f)) * (0.6f + 0.4f * open) * 0.75f;
                    float mx = sx + sd * MathF.Cos(rad) * len * 0.75f, my = sy + MathF.Sin(rad) * len * 0.75f;
                    float nx = sx + sd * MathF.Cos(rad2) * len2, ny = sy + MathF.Sin(rad2) * len2;
                    if (Hash(fr * 7 + k + sd) < 0.5f + 0.4f * e) Strike(mx, my, nx, ny, 0.10f, fr + k, a * 0.7f, o);
                }
            }
            o.Add(new Spr(CloudFlash, sx, sy, 0.45f, 0.45f, 0, 0.5f + 0.4f * e));
        }
    }

    /// <summary>Ao ligar a Corrente: clarão, anel elétrico se espalhando e seis raios saindo da pedra para fora.</summary>
    void StormBurst(float e, float t, int level, float gx, float gy, List<Spr> o)
    {
        int li = Math.Clamp(level, 0, 7);
        if (_prevE[li] < 0.02f && e >= 0.02f && t > _prevT[li]) _burstAt[li] = t;   // só ao ligar de verdade (não no mesmo quadro)
        _prevT[li] = t;
        _prevE[li] = e;
        float p = (t - _burstAt[li]) / 0.9f;
        if (p < 0f || p > 1f || e < 0.01f) return;
        float q = 1f - (1f - p) * (1f - p);
        o.Add(new Spr(Halo, 0, 0.05f, 1.5f + 1.2f * q, 1.5f + 1.2f * q, 0, (1f - p) * (1f - p)));
        float rs = 0.8f + 2.4f * q;
        o.Add(new Spr(ERing, 0, 0.05f, rs, rs, p * 40f, 1f - p));
        if (p < 0.45f)
        {
            int fr = (int)MathF.Floor(t * 20f);
            float a = 1f - p / 0.45f;
            for (int k = 0; k < 6; k++)
            {
                float ang = k / 6f * MathF.Tau + 0.3f + Hash(k * 7) * 0.3f;
                float r0 = 0.42f, r1 = 0.42f + 0.95f * Math.Min(1f, p / 0.2f);
                Strike(MathF.Cos(ang) * r0, 0.05f + MathF.Sin(ang) * r0, MathF.Cos(ang) * r1, 0.05f + MathF.Sin(ang) * r1, 0.22f, fr + k, a, o);
            }
        }
    }

    /// <summary>
    /// Lendária do Caos: buraco negro atrás da pedra, sempre presente. Encaixada ele fica menor e girando devagar;
    /// ativa cresce, o disco acelera, e quando a estrela tenta escapar ele se abre ainda mais.
    /// </summary>
    void BlackHole(float e, float t, float cy, List<Spr> o)
    {
        float esc = Clamp01(_esc * 1.6f);
        float hs = 2.15f + 0.45f * e + 0.4f * esc;
        float dp = t * (0.12f + 0.25f * e + 0.6f * esc); dp -= MathF.Floor(dp);
        float fp = dp * DiskBack.Length; int d0 = (int)fp % DiskBack.Length, d1 = (d0 + 1) % DiskBack.Length;
        float a = 0.75f + 0.25f * e;
        float hy = cy + 0.10f * e;
        o.Add(new Spr(Halo, 0, hy, hs * 1.1f, hs * 1.1f, 0, 0.25f + 0.35f * e));
        o.Add(new Spr(HoleTex, 0, hy, hs * 0.98f, hs * 0.98f, 0, a));
        o.Add(new Spr(DiskBack[d0], 0, hy, hs, hs, -12f, a * (1f - (fp - MathF.Floor(fp)))));
        o.Add(new Spr(DiskBack[d1], 0, hy, hs, hs, -12f, a * (fp - MathF.Floor(fp))));
    }

    /// <summary>
    /// Implosão ao ligar a Corrente: a energia em volta é sugada para dentro da estrela (pontos roxos correndo em
    /// espiral para o centro) e, ao chegar, solta uma onda de choque roxa com um clarão.
    /// </summary>
    void ChaosImplode(float e, float t, int level, float gx, float gy, List<Spr> o)
    {
        int li = Math.Clamp(level, 0, 7);
        if (_prevE[li] < 0.02f && e >= 0.02f && t > _prevT[li]) _burstAt[li] = t;   // só ao ligar de verdade (não no mesmo quadro)
        _prevT[li] = t;
        _prevE[li] = e;
        float p = (t - _burstAt[li]) / 1.3f;
        if (p < 0f || p > 1f) return;
        if (p < 0.55f)
        {
            float q = p / 0.55f, qq = q * q;
            for (int k = 0; k < 20; k++)
            {
                float a0 = k / 20f * MathF.Tau + Hash(k * 7) * 0.4f;
                float r = (1.5f + 0.4f * Hash(k * 3)) * (1f - qq);
                float a = a0 + qq * 2.2f;
                float sz = 0.08f + 0.10f * qq;
                o.Add(new Spr(ChainPulse, gx + MathF.Cos(a) * r, gy + MathF.Sin(a) * r, sz, sz, 0, Clamp01(q * 3f) * (1f - qq * 0.3f)));
            }
        }
        else
        {
            float q = (p - 0.55f) / 0.45f, qo = 1f - (1f - q) * (1f - q);
            float sz = 0.6f + 2.6f * qo;
            o.Add(new Spr(Shock, gx, gy, sz, sz, 0, (1f - q)));
            o.Add(new Spr(StarCore, gx, gy, 1.4f * (1f - q * 0.5f), 1.4f * (1f - q * 0.5f), t * 40f, (1f - q) * (1f - q)));
        }
    }

    /// <summary>Pulso da batida de asa do morcego de cristal (pico quando as asas fecham), só com a Corrente ativa.</summary>
    static float WingBeat(float t, float e)
    {
        float ph = t * 3.4f / MathF.Tau; ph -= MathF.Floor(ph);
        return e * MathF.Exp(-Sq((ph - 0.5f) / 0.09f));
    }

    /// <summary>
    /// Lendária: bando de morceguinhos de cristal voando em volta da pedra numa órbita inclinada, cada um batendo
    /// as asas no seu tempo. front = só os que estão passando na frente da pedra (os de trás vão antes dela).
    /// </summary>
    void BatSwarm(float e, float t, float cy, bool front, List<Spr> o)
    {
        const int N = 6;
        for (int k = 0; k < N; k++)
        {
            float sp = 0.9f + 0.25f * Hash(k * 7);
            float ang = t * 0.55f * sp + k * MathF.Tau / N + 0.3f * MathF.Sin(t * 0.7f + k);
            float depth = MathF.Sin(ang);                       // > 0: na frente
            if ((depth > 0f) != front) continue;
            float rx = 1.05f + 0.08f * MathF.Sin(t * 0.9f + k * 2f), ry = 0.42f;
            float x = MathF.Cos(ang) * rx, y = cy + 0.15f + depth * ry * -0.35f + MathF.Sin(ang * 2f + k) * 0.10f + MathF.Cos(ang) * 0.18f;
            float sc = 0.46f * (0.80f + 0.20f * depth);
            float fl = 0.5f - 0.5f * MathF.Cos(t * (6.5f + k * 0.7f) + k * 1.3f);
            int fi = Math.Clamp((int)MathF.Round((1f - 0.6f * fl) * (CBat.Length - 1)), 0, CBat.Length - 1);
            float tilt = -MathF.Sin(ang) * 0f + MathF.Cos(ang) * 12f;
            o.Add(new Spr(CBat[fi], x, y, sc, sc, tilt, e * (front ? 1f : 0.75f)));
        }
    }

    /// <summary>
    /// Energia presa na pedra de gelo: um brilho rondando lá dentro, trincas antigas apagadas que reacendem de leve,
    /// e de tempos em tempos (sem ritmo certo) a energia corre para um ponto, bate na casca e abre uma rede de
    /// trincas acesas que se espalha, pulsa e vai fechando/apagando.
    /// </summary>
    void IceEnergy(float e, float t, List<Spr> o)
    {
        float k = 0.75f + 0.25f * e;
        o.Add(new Spr(IceCore, 0, 0, 1, 1, 0, k * (0.45f + 0.35f * GemArt.SmoothNoise(t * 1.3f, 4))));
        o.Add(new Spr(IceDormant, 0, 0, 1, 1, 0, k * (0.25f + 0.35f * GemArt.SmoothNoise(t * 0.9f, 8))));
        // Dois "eventos" independentes e lentos, cada um com seu tempo: a trinca abre aos poucos, fica acesa
        // (só respirando de leve) e vai apagando devagar. Sem clarão nem tremulação.
        for (int lane = 0; lane < 2; lane++)
        {
            float per = (lane == 0 ? 5.2f : 7.3f) - 1.2f * e;
            float u = t / per + lane * 0.5f; int cyc = (int)MathF.Floor(u); u -= cyc;
            if (Hash(cyc * 11 + lane * 5 + 3) < 0.3f) continue;      // às vezes não acontece nada
            int h = (int)(Hash(cyc * 17 + lane * 29) * IceHits) % IceHits;
            float g = u / 0.18f * 3f;                                   // abre em 3 tempos, misturados
            int st = Math.Min(2, (int)g);
            float fadeIn = Math.Min(1f, u / 0.05f);
            float fade = u < 0.55f ? 1f : Math.Max(0f, 1f - (u - 0.55f) / 0.40f);
            float breathe = 0.85f + 0.15f * MathF.Sin(t * 1.8f + lane * 2f);
            float a = k * fadeIn * fade * breathe;
            o.Add(new Spr(IceCrack[h * 3 + st], 0, 0, 1, 1, 0, Math.Min(1f, a * (st < 2 ? 1f - (g - st) : 1f))));
            if (st < 2) o.Add(new Spr(IceCrack[h * 3 + st + 1], 0, 0, 1, 1, 0, Math.Min(1f, a * (g - st))));
        }
    }

    /// <summary>
    /// Fios de gosma entre o olho e o encaixe: esticam e afinam quando o olho sobe, arrebentam
    /// (a metade de cima encolhe para o olho, a de baixo cai na poça) e voltam a se formar.
    /// </summary>
    void GooStrands(float e, float t, float gx, float gy, float s, List<Spr> o)
    {
        float[] xo = { -0.13f, 0.02f, 0.14f }, per = { 3.4f, 4.3f, 3.8f }, ph = { 0.1f, 0.55f, 0.8f }, wd = { 0.10f, 0.13f, 0.09f };
        for (int k = 0; k < 3; k++)
        {
            float tx = gx + xo[k] * s, ty = gy - 0.10f * s;                 // embaixo do olho
            float bx = xo[k] * 0.85f, by = -0.06f + 0.02f * MathF.Sin(t * 1.3f + k);   // fundo do encaixe
            // Ciclo: ligado afinando -> arrebenta -> pedaços se recolhem -> fio novo sobe da poça.
            float u = t / per[k] + ph[k]; u -= MathF.Floor(u);
            float stretch = Math.Clamp((ty - by) / 0.30f, 0f, 1.6f);
            float wob = 0.012f * MathF.Sin(t * 2.7f + k * 2f);
            if (u < 0.62f || e < 0.6f)
            {
                // Ligado: quanto mais esticado e mais perto de arrebentar, mais fino no meio.
                float neckT = e < 0.6f ? stretch * 0.5f : 0.35f + 0.65f * (u / 0.62f);
                int fi = Math.Clamp((int)(neckT * 5f + 0.5f), 0, 5) + (k == 1 ? 6 : 0);
                Strand(GooStrand[fi], bx, by, tx + wob, ty, wd[k] / MathF.Sqrt(Math.Max(0.5f, stretch)), e, o);
            }
            else if (u < 0.86f)
            {
                // Arrebentou: cada metade encolhe para o seu lado, com a ponta em gota.
                float q = (u - 0.62f) / 0.24f, len = (ty - by) * 0.5f * (1f - q * q);
                if (len > 0.01f)
                {
                    Strand(GooDrip, tx, ty, tx + wob, ty - len, wd[k], e, o, true);
                    Strand(GooDrip, bx, by, bx, by + len * 0.8f, wd[k] * 0.9f, e, o, true);
                }
            }
            else
            {
                // Fio novo subindo da poça até alcançar o olho.
                float q = (u - 0.86f) / 0.14f, q2 = q * q * (3f - 2f * q);
                float hy = by + (ty - by) * q2;
                if (q < 0.97f) Strand(GooDrip, bx, by, bx + (tx - bx) * q2, hy, wd[k] * 0.9f, e, o, true);
                else Strand(GooStrand[2 + (k == 1 ? 6 : 0)], bx, by, tx + wob, ty, wd[k], e, o);
            }
        }
    }

    /// <summary>Desenha um fio da textura vertical esticado entre (ax, ay) e (bx, by).</summary>
    static void Strand(int tex, float ax, float ay, float bx, float by, float w, float a, List<Spr> o, bool fromA = false)
    {
        float dx = bx - ax, dy = by - ay, len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.005f) return;
        // Textura em pé (base embaixo); para pedaços, a base grossa fica no ponto A.
        float rot = MathF.Atan2(-dx, dy) * 180f / MathF.PI;
        o.Add(new Spr(tex, (ax + bx) * 0.5f, (ay + by) * 0.5f, w / 0.44f, len * 1.06f, rot, a));
    }

    void LiveEye(float e, float t, float gx, float gy, float s, float breath, List<Spr> o, int part = 3)
    {
        if ((part & 1) != 0 && e > 0.001f)
        {
            int[] tex = { M4, M5, M6 };
            // Garra de tentáculos: dois descem até o fundo do buraco, dois abraçam as laterais do olho.
            float[] angs = { 150f, -150f, 72f, -72f };
            float[] lens = { 0.42f, 0.42f, 0.66f, 0.66f };
            for (int k = GooStrand.Length > 0 ? 2 : 0; k < 4; k++)   // 3D: os fios de gosma substituem os dois de baixo
            {
                float baseAng = angs[k] + 7f * MathF.Sin(t * 2.1f + k * 1.9f) + 4f * MathF.Sin(t * 4.3f + k);
                float len = lens[k] * e * (1f + 0.07f * MathF.Sin(t * 3f + k));
                float ang = baseAng * MathF.PI / 180f;
                float dx = -MathF.Sin(ang), dy = MathF.Cos(ang);
                float bx = gx, by = gy - 0.06f;
                o.Add(new Spr(TentTex(k % 3, t + k * 0.37f, e), bx + dx * len * 0.5f, by + dy * len * 0.5f, len * 0.85f, len, baseAng, e));
            }
        }
        if ((part & 2) == 0) return;
        // Para onde o olho olha: alvo novo a cada ~1,7 s, deslizando suave.
        float seg = t / 1.7f; int si = (int)MathF.Floor(seg); float f = seg - si;
        float sm = f < 0.22f ? Sq(f / 0.22f) * (3f - 2f * f / 0.22f) : 1f;
        float lx0 = (Hash(si * 7 + 1) - 0.5f) * 0.11f, ly0 = (Hash(si * 11 + 4) - 0.5f) * 0.03f;
        float lx1 = (Hash(si * 7 + 8) - 0.5f) * 0.11f, ly1 = (Hash(si * 11 + 11) - 0.5f) * 0.03f;
        float lx = (lx0 + (lx1 - lx0) * sm) * s, ly = (ly0 + (ly1 - ly0) * sm) * s;
        if (EyeFrames.Length > 0)
        {
            // 3D: globo ocular de verdade (íris projetada na esfera), um pouco menor para a moldura lapidada aparecer.
            float es = s * 0.90f;
            float fx = Math.Clamp((lx / s / 0.055f + 1f) * 0.5f, 0f, 1f), fy = Math.Clamp((ly / s / 0.015f + 1f) * 0.5f, 0f, 1f);
            int ix = (int)MathF.Round(fx * (EyeNX - 1)), iy = (int)MathF.Round(fy * (EyeNY - 1));
            int b0 = ix * EyeNY + iy, half = EyeNX * EyeNY;
            if (EyeGoo.Length > 0)
            {
                // Gosma escorrendo no branco do olho (a íris boia por cima).
                float gp = t * (0.22f + 0.35f * e) + KillBoost(); gp -= MathF.Floor(gp);
                float gpos = gp * EyeGoo.Length; int g0 = (int)gpos % EyeGoo.Length, g1 = (g0 + 1) % EyeGoo.Length;
                o.Add(new Spr(EyeGoo[g0], gx, gy, es, es, 0, 1f));
                o.Add(new Spr(EyeGoo[g1], gx, gy, es, es, 0, gpos - MathF.Floor(gpos)));
            }
            o.Add(new Spr(EyeFrames[b0], gx, gy, es, es, 0, 1f));
            float sl = Math.Clamp(e * (1f + 0.25f * breath), 0f, 1f);
            if (sl > 0.01f) o.Add(new Spr(EyeFrames[half + b0], gx, gy, es, es, 0, sl));
            float lid3 = 0.55f * (1f - e);
            float bu3 = t / 5.3f; bu3 -= MathF.Floor(bu3);
            if (bu3 < 0.05f) lid3 = Math.Max(lid3, MathF.Sin(bu3 / 0.05f * MathF.PI));
            int li3 = (int)MathF.Round(lid3 * (Lids.Length - 1));
            if (li3 > 0) o.Add(new Spr(Lids[li3], gx, gy, es, es, 0, 1f));
            return;
        }
        o.Add(new Spr(Sclera, gx, gy, s, s, 0, 1f));
        float isz = 0.33f * s * (1f + 0.04f * breath);
        o.Add(new Spr(Iris, gx + lx, gy + ly, isz, isz, t * 14f, 1f));
        // Pupila: arredondada em repouso, fenda fininha ativa (prestes a dar o bote).
        float pw = (0.085f - 0.055f * e) * (1f - 0.25f * breath) * s;
        o.Add(new Spr(Pupil, gx + lx * 1.15f, gy + ly * 1.15f, pw, 0.27f * s, 0, 1f));
        // Pálpebras: meio fechadas (sonolentas) em repouso, arregaladas ativa; piscada a cada ~5 s.
        float lid = 0.55f * (1f - e);
        float bu = t / 5.3f; bu -= MathF.Floor(bu);
        if (bu < 0.05f) lid = Math.Max(lid, MathF.Sin(bu / 0.05f * MathF.PI));
        int li = (int)MathF.Round(lid * (Lids.Length - 1));
        if (li > 0) o.Add(new Spr(Lids[li], gx, gy, s, s, 0, 1f));
    }

    /// <summary>
    /// Gelo: brilho azul oscilando dentro do gelo escuro, geada fosca quando encaixada
    /// e cristais congelando a estrela, que trincam e explodem em ciclo quando ativa.
    /// </summary>
    void TrueIce(float e, float t, float gx, float gy, float s, List<Spr> o, bool inCube = false)
    {
        if (GeloMode == 6)
        {
            // Coração congelado: a cada batida o vulto fica nítido, o gelo estala e brilha.
            // Com a Corrente ativa o coração acelera e os olhos se abrem no pico da batida.
            float hb = FrozenHeart(t, e);
            if (e < 0.999f) o.Add(new Spr(IceGlowB, gx, gy, s, s, 0, 0.3f * (1f - e)));
            o.Add(new Spr(VampSharp, gx, gy, s, s, 0, 0.55f * Math.Min(1f, hb)));
            float open = e * Math.Min(1f, hb * 1.3f);
            o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, open));
            float cr = e * (0.3f + 0.7f * Math.Min(1f, hb));
            int ci = Math.Min(BlockCracks.Length - 1, (int)(cr * BlockCracks.Length));
            if (cr > 0.05f) o.Add(new Spr(BlockCracks[ci], gx, gy, s, s, 0, Math.Min(1f, cr * 1.3f)));
            o.Add(new Spr(GemGlow, gx, gy, s * (1.06f + 0.05f * hb), s * (1.06f + 0.05f * hb), 0, 0.10f + 0.30f * Math.Min(1f, hb) * (0.4f + 0.6f * e)));
            // Cacos de gelo na base do bloco, dos dois lados.
            float[] sxs = { -0.27f, -0.20f, 0.22f, 0.29f }, sh = { 0.20f, 0.13f, 0.15f, 0.22f }, sr = { 18f, -6f, 8f, -16f };
            for (int k = 0; k < 4; k++)
                o.Add(new Spr(Particle, gx + sxs[k] * s, gy - 0.34f * s + sh[k] * 0.4f * s, sh[k] * 0.45f * s, sh[k] * s, sr[k], 0.95f));
            return;
        }
        if (GeloMode == 5)
        {
            // Runa acesa: pulsa fraca em repouso, forte e viva com a Corrente ativa.
            float pr = 0.5f + 0.5f * MathF.Sin(t * 2.4f) * MathF.Sin(t * 0.8f + 0.5f);
            if (e < 0.999f) o.Add(new Spr(IceGlowB, gx, gy, s, s, 0, 0.55f * (1f - e)));     // geada leve encaixada
            o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, Math.Clamp(0.40f + 0.25f * pr + e * (0.45f + 0.1f * pr), 0f, 1f)));
            if (e > 0.01f) o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, e * (0.3f + 0.4f * pr)));   // segunda passada: brilho forte
            o.Add(new Spr(GemGlow, gx, gy, s * 1.08f, s * 1.08f, 0, e * (0.20f + 0.25f * pr)));
            return;
        }
        if (GeloMode == 1)
        {
            // Coração congelado: o brilho azul bate devagar dentro do gelo escuro.
            float b = Beat(t, 40f + 26f * e);
            o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, Math.Clamp(0.25f + 0.65f * b + 0.1f * e, 0f, 1f)));
            o.Add(new Spr(IceGlowB, gx, gy, s, s, 0, Math.Clamp(0.15f + 0.3f * MathF.Sin(t * 1.1f) * MathF.Sin(t * 0.6f) + 0.4f * b, 0f, 1f)));
            o.Add(new Spr(GemGlow, gx, gy, s * (1.05f + 0.08f * b), s * (1.05f + 0.08f * b), 0, 0.35f * b * (0.4f + 0.6f * e)));
            if (e < 0.999f) o.Add(new Spr(FrostCoat, gx, gy, s, s, 0, 0.85f * (1f - e)));
            return;
        }
        if (GeloMode == 3)
        {
            float osc3 = 0.5f + 0.5f * MathF.Sin(t * 2.3f) * MathF.Sin(t * 0.9f + 0.6f);
            o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, 0.3f + 0.5f * osc3));
            o.Add(new Spr(IceGlowB, gx, gy, s, s, 0, 0.25f + 0.5f * (1f - osc3)));
            if (e < 0.999f) o.Add(new Spr(FrostCoat, gx, gy, s, s, 0, 0.85f * (1f - e)));
            return;
        }
        if (GeloMode == 4)
        {
            // Prisão de gelo: a estrela empurra, brilha forte, o bloco trinca e solta vapor, mas não quebra.
            float pz = e * MathF.Pow(Math.Max(0f, MathF.Sin(t * 2.2f)), 3f) + e * 0.6f * MathF.Pow(Math.Max(0f, MathF.Sin(t * 5.1f + 1f)), 6f);
            pz = Math.Min(1f, pz);
            float osc4 = 0.5f + 0.5f * MathF.Sin(t * 2.3f) * MathF.Sin(t * 0.9f + 0.6f);
            o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, Math.Clamp(0.25f + 0.4f * osc4 + 0.6f * pz, 0f, 1f)));
            o.Add(new Spr(IceGlowB, gx, gy, s, s, 0, Math.Clamp(0.2f + 0.4f * (1f - osc4) + 0.5f * pz, 0f, 1f)));
            o.Add(new Spr(GemGlow, gx, gy, s * 1.15f, s * 1.15f, 0, 0.55f * pz));
            if (e < 0.999f) o.Add(new Spr(FrostCoat, gx, gy, s, s, 0, 0.85f * (1f - e)));
            float jx = 0.012f * pz * MathF.Sin(t * 70f), bs = s * 1.18f;
            // Na Lendária o bloco vira um cubo que prende a bola inteira.
            float bx = inCube ? jx : gx + jx, by = inCube ? 0.06f : gy;
            if (inCube) bs = 1.55f;
            o.Add(new Spr(Block, bx, by, bs, bs, 0, 1f));
            o.Add(new Spr(BlockFrost, bx, by, bs, bs, 0, 0.2f + 0.3f * (1f - e)));
            // Trincas: aumentam com a força do empurrão (e somem devagar, o gelo se refaz).
            float cr = e * (0.35f + 0.65f * pz);
            int ci = Math.Min(BlockCracks.Length - 1, (int)(cr * BlockCracks.Length));
            if (cr > 0.05f) o.Add(new Spr(BlockCracks[ci], bx, by, bs, bs, 0, Math.Min(1f, cr * 1.5f)));
            // Vapor gelado subindo do bloco.
            for (int k = 0; k < 4; k++)
            {
                float u = t / 1.8f + k / 4f; u -= MathF.Floor(u);
                float vx = gx + (Hash(k * 7 + (int)(t / 1.8f + k / 4f)) - 0.5f) * 0.5f * s;
                o.Add(new Spr(Mist, vx, gy + 0.45f * s + u * 0.35f, 0.35f + 0.3f * u, 0.18f + 0.12f * u, 0, e * (0.3f + 0.5f * pz) * MathF.Sin(MathF.PI * u)));
            }
            return;
        }
        var (grow, crack, burst, cyc) = IceCycle(t, e);
        float osc = 0.5f + 0.5f * MathF.Sin(t * 2.3f) * MathF.Sin(t * 0.9f + 0.6f);
        float push = crack * crack;                                    // fica mais forte antes de quebrar
        o.Add(new Spr(IceGlowA, gx, gy, s, s, 0, Math.Clamp(0.25f + 0.50f * osc + 0.15f * e + 0.45f * push, 0f, 1f)));
        o.Add(new Spr(IceGlowB, gx, gy, s, s, 0, Math.Clamp(0.20f + 0.50f * (1f - osc) + 0.12f * e + 0.45f * push, 0f, 1f)));
        if (e < 0.999f) o.Add(new Spr(FrostCoat, gx, gy, s, s, 0, 0.85f * (1f - e)));
        // Cristais crescendo em volta e por cima da estrela.
        float shake = crack > 0f ? 0.012f * MathF.Sin(t * 90f) * crack : 0f;
        if (grow > 0.01f)
            for (int k = 0; k < 9; k++)
            {
                // Crescem da parte de baixo e das laterais, subindo por cima da estrela.
                float a = (192f + k * 19.5f + (Hash(k * 17 + 3) - 0.5f) * 10f) * MathF.PI / 180f;
                float bx = gx + MathF.Cos(a) * 0.40f * s, by = gy + MathF.Sin(a) * 0.40f * s;
                float tilt = MathF.Atan2(MathF.Cos(a), -MathF.Sin(a)) * 180f / MathF.PI * 0.6f + 16f * (Hash(k * 5) - 0.5f);   // para dentro e para cima
                float len = (0.20f + 0.14f * Hash(k * 11 + 1)) * grow * s;
                float tr = tilt * MathF.PI / 180f;
                float dx = -MathF.Sin(tr), dy = MathF.Cos(tr);
                o.Add(new Spr(IceSpike, bx + dx * len * 0.5f + shake, by + dy * len * 0.5f, len * 0.42f, len, tilt, 0.78f));
            }
        if (crack > 0f) o.Add(new Spr(GemGlow, gx, gy, s * 1.1f, s * 1.1f, 0, 0.6f * crack));
        if (burst >= 0f)
        {
            // Estilhaços voando para fora e um clarão rápido.
            o.Add(new Spr(GemGlow, gx, gy, s * (1.1f + burst), s * (1.1f + burst), 0, 0.8f * (1f - burst)));
            for (int k = 0; k < 10; k++)
            {
                float a = (k * 36f + Hash(cyc * 31 + k) * 30f) * MathF.PI / 180f;
                float d = 0.18f + 0.65f * (1f - (1f - burst) * (1f - burst));
                float sz = (0.07f + 0.06f * Hash(cyc * 7 + k)) * (1f - 0.4f * burst);
                o.Add(new Spr(Particle, gx + MathF.Cos(a) * d, gy + MathF.Sin(a) * d - 0.15f * burst * burst, sz, sz,
                    a * 180f / MathF.PI + burst * 300f, e * (1f - burst)));
            }
        }
    }

    /// <summary>
    /// Asas de morcego de gelo: fechadas em volta do bloco quando encaixada (por cima dele),
    /// abrindo com tudo atrás da bola quando a Corrente é ativada, e batendo devagar.
    /// </summary>
    void IceWings(float e, float t, float gx, float gy, float cy, bool back, List<Spr> o)
    {
        float op = e * e * (3f - 2f * e);                              // abertura suave
        float a = back ? op : 1f - op;
        if (a < 0.01f) return;
        float flap = MathF.Sin(t * 1.6f) * op;
        for (int sd = -1; sd <= 1; sd += 2)
        {
            int tex = sd < 0 ? AuroraA : AuroraB;
            // Fechada: estreita, em pé, colada na lateral do bloco. Aberta: grande, para fora e para cima.
            float x = sd * (0.20f + 0.46f * op), y = (gy + 0.06f) * (1f - op) + (cy + 0.22f) * op;
            float w = 0.72f + (1.36f - 0.72f) * op, h = 0.58f + (1.32f - 0.62f) * op;
            float rot = sd * (78f * (1f - op)) + sd * 6f * flap;
            o.Add(new Spr(tex, x, y, w * (1f + 0.06f * flap), h, rot, a));
        }
    }

    /// <summary>
    /// Caos: mandíbula que gargalha (e ruge na explosão) e fogo roxo saindo das órbitas.
    /// </summary>
    void DemonSkull(float e, float t, float gx, float gy, float s, List<Spr> o) { }

    /// <summary>
    /// Caos: gárgula demoníaca. Encaixada parece estátua (olhos semicerrados, boca fechada);
    /// ativa rosna, os olhos pegam fogo e sai fumaça das narinas; na explosão ruge.
    /// </summary>
    void Gargoyle(float e, float t, float gx, float gy, float s, bool legend, List<Spr> o, bool front)
    {
        var (ch, bu, cyc) = Combust(t, e);
        float roar = bu >= 0f ? MathF.Sin(MathF.Min(1f, bu * 1.3f) * MathF.PI) : 0f;
        float snarl = e * (0.25f + 0.25f * ch + 0.1f * Math.Max(0f, MathF.Sin(t * 9f)));
        float open = Math.Min(1f, snarl + roar);
        if (!front)
        {
            o.Add(new Spr(SkullHorns, gx, gy, s, s, 0, 1f));
            // Interior da boca (aparece quando a mandíbula desce).
            o.Add(new Spr(MouthIn, gx, gy - 0.20f * s, s * 0.62f, s * (0.10f + 0.22f * open), 0, 0.6f + 0.4f * e));
            return;
        }
        o.Add(new Spr(SkullJaw, gx, gy - (0.01f + 0.12f * open) * s, s, s, 0, 1f));
        // Olhos: fenda fraca encaixada, fogo aberto ativa.
        float ey = 0.25f + 0.75f * e;
        float ea = 0.35f + 0.65f * e * (0.7f + 0.3f * ch) + 0.5f * roar;
        o.Add(new Spr(GarEyes, gx, gy + 0.035f * s, s, s * ey, 0, Math.Min(1f, ea)));
        // Fumaça das narinas.
        for (int k = 0; k < 4; k++)
        {
            float u = t / 1.4f + k / 4f; int c2 = (int)MathF.Floor(u); u -= c2;
            float sd = (k & 1) == 0 ? -1f : 1f;
            o.Add(new Spr(Mist, gx + sd * (0.035f + 0.06f * u) * s, gy - 0.09f * s + u * 0.18f * s, (0.10f + 0.16f * u) * s, (0.10f + 0.16f * u) * s, u * 90f, e * 0.55f * MathF.Sin(MathF.PI * u)));
        }
        // Lendária: de vez em quando cospe uma bola de fogo roxa (na explosão, um ciclo sim, um não).
        if (legend && bu >= 0f && (cyc & 1) == 0)
        {
            float g = 0.25f + 1.1f * MathF.Sqrt(bu);
            float fy = gy - (0.22f + 0.55f * bu) * s;          // a bola de fogo sai da boca e vem para frente/baixo
            o.Add(new Spr(FireBreath, gx, fy, g * 0.8f * s, g * 0.8f * s, bu * 60f, e * (1f - bu * bu)));
            o.Add(new Spr(FireBreath, gx, fy, g * 0.5f * s, g * 0.5f * s, -bu * 90f + 30f, e * (1f - bu)));
            for (int k = 0; k < 12; k++)
            {
                float ang = (k * 30f + Hash(cyc * 13 + k) * 25f) * MathF.PI / 180f;
                float d = (0.1f + 0.9f * bu) * s;
                o.Add(new Spr(Particle, gx + MathF.Cos(ang) * d, gy - (0.22f + 0.55f * bu) * s + MathF.Sin(ang) * d, 0.08f * s, 0.08f * s, 0, e * (1f - bu)));
            }
        }
    }

    /// <summary>
    /// Caos: fogo roxo tremulando dentro do cristal de chama e os olhos do vulto acesos
    /// (fracos encaixado, fortes carregando, clarão na explosão).
    /// </summary>
    void ChaosCrystal(float e, float t, float gx, float gy, float s, List<Spr> o)
    {
        var (ch, bu, _) = Combust(t, e);
        float fl = 0.5f + 0.5f * MathF.Sin(t * 7.3f) * MathF.Sin(t * 3.1f + 1f);
        o.Add(new Spr(FlameInA, gx, gy, s, s * (1f + 0.03f * fl), 0, Math.Clamp(0.15f + 0.25f * fl + 0.30f * ch, 0f, 1f)));
        o.Add(new Spr(FlameInB, gx, gy, s, s * (1f + 0.03f * (1f - fl)), 0, Math.Clamp(0.12f + 0.25f * (1f - fl) + 0.25f * ch, 0f, 1f)));
        float flash = bu >= 0f ? 1f - bu : 0f;
        float eyes = 0.35f + 0.65f * e * (0.6f + 0.4f * ch) + flash;
        o.Add(new Spr(ChaosEyes, gx, gy, s, s, 0, Math.Min(1f, eyes)));
        o.Add(new Spr(GemGlow, gx, gy, s * 1.08f, s * 1.08f, 0, 0.12f + 0.3f * ch + 0.6f * flash));
    }

    /// <summary>Bola rúnica: redemoinhos de energia girando e a runa acesa no centro.</summary>
    void RuneOrb(float e, float t, float gx, float gy, float s, (float, float, int, float, float) f, List<Spr> o)
    {
        // Energia oscilante: núcleo de plasma pulsando e dois redemoinhos que se alternam.
        float sp = 1f + 1.5f * e + 3f * f.Item2;
        float osc = 0.5f + 0.5f * MathF.Sin(t * 2.6f) * MathF.Sin(t * 1.1f + 0.7f);
        float pz = 0.80f + 0.12f * MathF.Sin(t * 4.3f) + 0.10f * f.Item1;
        if (StarFrames.Length > 0)
        {
            // Estrela de cristal: energia roxa girando atrás, a estrela girando devagar (rápido na briga) e núcleo aceso.
            o.Add(new Spr(Plasma, gx, gy, s * pz * 1.15f, s * pz * 1.15f, t * 20f, Math.Clamp(0.30f + 0.30f * osc + 0.2f * e + 0.4f * f.Item5, 0f, 1f)));
            o.Add(new Spr(OrbSwirlA, gx, gy, s * 1.2f, s * 1.2f, -t * 35f * sp, (0.15f + 0.35f * osc) * (0.4f + 0.6f * e)));
            float rp = t * (0.28f + 0.6f * f.Item2); rp -= MathF.Floor(rp);
            rp *= e * e * (3f - 2f * e);                                   // parada (alinhada com o encaixe) quando inativa
            float yaw = rp * MathF.Tau;
            var R = System.Numerics.Matrix4x4.CreateRotationX(0.25f) * System.Numerics.Matrix4x4.CreateRotationY(yaw);
            int ns = SpikeDir.Length / 5;
            // Pontas: cada uma estica e recolhe no seu tempo (instável); na briga todas esticam juntas.
            Span<float> tipX = stackalloc float[16], tipY = stackalloc float[16], tipZ = stackalloc float[16];
            for (int pass = 0; pass < 2; pass++)
            {
                for (int k = 0; k < ns; k++)
                {
                    var d = System.Numerics.Vector3.Transform(new System.Numerics.Vector3(SpikeDir[k * 5], SpikeDir[k * 5 + 1], SpikeDir[k * 5 + 2]), R);
                    if ((d.Z >= 0f) != (pass == 1)) continue;
                    float grow = 1f + e * (0.38f * (GemArt.SmoothNoise(t * 1.6f + k * 3.7f, k + 40) - 0.45f)) + 0.45f * f.Item2 + 0.25f * f.Item5;
                    float len = SpikeDir[k * 5 + 3] * grow, w = SpikeDir[k * 5 + 4];
                    float half = 0.5f * s;
                    float ex = d.X * len * half, ey = d.Y * len * half;
                    float pl = MathF.Sqrt(ex * ex + ey * ey);
                    tipX[k] = gx + ex; tipY[k] = gy + ey; tipZ[k] = d.Z;
                    if (pl < 0.01f) continue;
                    float rot = MathF.Atan2(-ex, ey) * 180f / MathF.PI;
                    o.Add(new Spr(SpikeTex, gx + ex * 0.5f, gy + ey * 0.5f, w * s * 1.15f, pl / 0.95f, rot, 1f));
                }
                if (pass == 0)
                {
                    // Núcleo facetado entre as pontas de trás e as da frente.
                    float fpos = rp * 4f * StarFrames.Length; int fi = (int)fpos;
                    o.Add(new Spr(StarFrames[fi % StarFrames.Length], gx, gy, s, s, 0, 1f));
                }
            }
            // Faíscas de plasma pulando entre pontas vizinhas da frente, sem ritmo certo.
            if (e > 0.05f && ArcTex.Length > 0)
                for (int lane = 0; lane < 3; lane++)
                {
                    float u = t / (0.55f + 0.2f * lane) + lane * 0.3f; int cyc = (int)MathF.Floor(u); u -= cyc;
                    if (Hash(cyc * 7 + lane * 31) < 0.45f || u > 0.35f) continue;
                    int a = (int)(Hash(cyc * 13 + lane) * ns) % ns, b = (a + 1 + (int)(Hash(cyc * 5 + lane * 3) * 3f)) % ns;
                    if (tipZ[a] < -0.2f || tipZ[b] < -0.2f) continue;
                    float fl = 1f - u / 0.35f;
                    Strand(ArcTex[(cyc + lane) % ArcTex.Length], tipX[a], tipY[a], tipX[b], tipY[b], 0.10f * s, e * fl, o);
                }
            float cz = 0.55f + 0.10f * MathF.Sin(t * 4.3f) + 0.25f * e * osc + 0.4f * f.Item5;
            o.Add(new Spr(StarCore, gx, gy, s * cz, s * cz, t * 30f, Math.Clamp(0.6f + 0.3f * osc + 0.3f * f.Item5, 0f, 1f)));
            OrbitRunes(e, t, gx, gy, s, true, o);
            if (_lv >= Lustrosa && e > 0.01f) Rifts(e, t, o);
            return;
        }
        o.Add(new Spr(Plasma, gx, gy, s * pz, s * pz, t * 20f, Math.Clamp(0.45f + 0.35f * osc + 0.2f * e + 0.4f * f.Item5, 0f, 1f)));
        o.Add(new Spr(OrbSwirlA, gx, gy, s, s, -t * 35f * sp, 0.25f + 0.6f * osc));
        o.Add(new Spr(OrbSwirlB, gx, gy, s * 0.92f, s * 0.92f, t * 48f * sp + 30f, 0.25f + 0.6f * (1f - osc)));
        o.Add(new Spr(GemGlow, gx, gy, s * (1.05f + 0.1f * f.Item2), s * (1.05f + 0.1f * f.Item2), 0, 0.05f + 0.2f * e * f.Item1 + 0.5f * f.Item5));
        if (OrbShell.Length > 0)
        {
            // Casca de cristal por cima da energia: gira devagar (mais rápido com a Corrente ativa).
            o.Add(new Spr(OrbShell[0], gx, gy, s, s, 0, 1f));
        }
        OrbitRunes(e, t, gx, gy, s, true, o);
        if (_lv >= Lustrosa && e > 0.01f) Rifts(e, t, o);
    }

    /// <summary>Fendas no espaço abrindo e fechando em volta da bola, soltando fagulhas.</summary>
    void Rifts(float e, float t, List<Spr> o)
    {
        int n = _lv >= Lendaria ? 4 : _lv >= Radiante ? 3 : 2;
        float boost = _lv >= Lendaria ? Clamp01(_esc * 1.5f) : 0f;
        for (int k = 0; k < n; k++)
        {
            float u = t / 2.3f + k / (float)n; int cyc = (int)MathF.Floor(u); u -= cyc;
            float open = MathF.Sin(MathF.PI * Math.Min(1f, u / 0.7f));
            if (u > 0.7f) open = 0f;
            open = Math.Max(open, boost);
            if (open <= 0.02f) continue;
            float ang = (Hash(k * 17 + cyc * 7) * 360f) * MathF.PI / 180f;
            float r = 0.68f + 0.35f * Hash(k * 5 + cyc * 3);
            float x = MathF.Cos(ang) * r, y = 0.08f + MathF.Sin(ang) * r * 0.85f;
            float rot = Hash(k * 11 + cyc) * 180f;
            o.Add(new Spr(Rift, x, y, 0.36f, 0.36f * (0.15f + 0.85f * open), rot, e * open));
            for (int q = 0; q < 2; q++)
            {
                float pu = (u * 3f + q * 0.5f) % 1f;
                float pa = rot * MathF.PI / 180f + MathF.PI / 2f * (q == 0 ? 1f : -1f);
                o.Add(new Spr(Particle, x + MathF.Cos(pa) * pu * 0.2f, y + MathF.Sin(pa) * pu * 0.2f + pu * 0.08f, 0.06f, 0.06f, 0, e * open * (1f - pu)));
            }
        }
    }

    /// <summary>Runas pequenas flutuando em órbita inclinada em volta da bola (metade de trás atrás dela).</summary>
    void OrbitRunes(float e, float t, float gx, float gy, float s, bool front, List<Spr> o)
    {
        int n = Math.Min(OrbGlyphs.Length, 2 + _lv);                 // Bruta 2 runas ... Dourada 6
        int rings = _lv >= Lustrosa ? 2 : 1;
        float spread = _lv >= Lendaria ? Clamp01(_esc * 1.6f) : 0f;   // Lendária: as runas abrem num círculo grande ao escapar
        for (int ring = 0; ring < rings; ring++)
        {
            float dir = ring == 0 ? 1f : -1f;
            float spin = dir * t * (0.5f + 0.7f * e) + ring * 0.5f;
            float tilt = ring == 0 ? 0.30f : -0.22f;
            float rr = ring == 0 ? 0.47f : 0.60f;
            for (int k = 0; k < n; k++)
            {
                float a = spin + k * MathF.Tau / n;
                float z = MathF.Sin(a) * dir;
                float zz = z * (1f - spread);
                if ((zz >= 0f) != front) continue;
                float r = (rr + spread * (0.55f + 0.15f * ring)) * s;
                float flat = tilt * (1f - spread) + spread;                    // vira círculo de frente
                float x = gx + MathF.Cos(a) * r, y = gy + MathF.Sin(a) * r * flat + 0.04f * s * MathF.Sin(t * 2f + k * 1.7f) * (1f - spread) + 0.06f * s * (1f - spread);
                float sz = s * (0.15f + 0.04f * zz + 0.05f * spread);
                float flick = 0.75f + 0.25f * MathF.Sin(t * 5f + k * 2.1f + ring);
                o.Add(new Spr(OrbGlyphs[(k + ring * 3) % OrbGlyphs.Length], x, y, sz, sz, spread * (a * 180f / MathF.PI - 90f),
                    Math.Min(1f, (0.45f + 0.35f * zz + 0.4f * spread) * (0.6f + 0.4f * e) * flick)));
            }
        }
    }

    /// <summary>
    /// Correntes de magia prendendo a bola (ancoradas embaixo). Uma arrebenta de vez em quando,
    /// a ponta solta chicoteia, depois dispara de volta e gruda na bola com um clarão.
    /// </summary>
    void MagicChains(float e, float t, float gx, float gy, float s, (float, float, int, float, float) f, List<Spr> o)
    {
        OrbitRunes(e, t, gx, gy, s, false, o);
        float[] anchors = { 205f, 270f, 335f };
        float orbR = 0.30f * s;
        for (int c = 0; c < 3; c++)
        {
            float a = anchors[c] * MathF.PI / 180f;
            float ax = MathF.Cos(a) * 0.44f, ay = MathF.Sin(a) * 0.44f;
            float dx0 = ax - gx, dy0 = ay - gy, dl = MathF.Sqrt(dx0 * dx0 + dy0 * dy0) + 1e-4f;
            float bx = gx + dx0 / dl * orbR, by = gy + dy0 / dl * orbR;     // ponto da bola virado para a âncora
            bool broken = f.Item3 == c;
            float ex = bx, ey = by;
            if (broken)
            {
                // Ponta solta caída e chicoteando; ao reconectar, dispara até a bola.
                float lx = ax + (bx - ax) * 0.55f + 0.10f * MathF.Sin(t * 13f + c), ly = ay + (by - ay) * 0.35f - 0.08f;
                float r = f.Item4;
                ex = lx + (bx - lx) * r; ey = ly + (by - ly) * r;
            }
            float dx = ex - ax, dy = ey - ay;
            float len = MathF.Sqrt(dx * dx + dy * dy);
            if (len < 0.02f) continue;
            float slack = (1f - e) * 0.05f + (broken ? 0.06f : 0.01f) * MathF.Sin(t * 5f + c);
            int n = Math.Max(3, (int)(len / 0.055f));
            float ang = MathF.Atan2(dy, dx) * 180f / MathF.PI;
            float glowPulse = (0.55f + 0.06f * _lv) * (0.75f + 0.25f * MathF.Sin(t * 6f + c * 2f)) + 0.4f * f.Item1;
            float th = 0.80f + 0.07f * _lv;                               // elos mais grossos conforme evolui
            o.Add(new Spr(MLinkFace, ax, ay, 0.13f, 0.13f, 0, 1f));
            for (int i = 1; i <= n; i++)
            {
                float u = i / (float)n;
                float sag = slack * 4f * u * (1f - u);
                float x = ax + dx * u, y = ay + dy * u - sag;
                bool face = (i & 1) == 0;
                o.Add(new Spr(face ? MLinkFace : MLinkEdge, x, y, (face ? 0.11f : 0.10f) * th, (face ? 0.078f : 0.04f) * th, ang, Math.Min(1f, glowPulse)));
                if (face && _lv >= Radiante && (i & 3) == 2)
                    o.Add(new Spr(LinkRune, x, y, 0.07f * th, 0.07f * th, 0, Math.Min(1f, glowPulse) * (0.6f + 0.4f * MathF.Sin(t * 4f + i))));
            }
            if (broken && f.Item4 > 0.9f) o.Add(new Spr(Glint, ex, ey, 0.35f, 0.35f, t * 90f, 1f));      // clarão ao grudar
            if (ChainPulse >= 0 && !broken && e > 0.02f)
                for (int pk = 0; pk < 2; pk++)
                {
                    // Pulsos de energia correndo pelos elos, da âncora até a estrela.
                    float u = t * (0.55f + 0.5f * e) + c * 0.31f + pk * 0.5f; u -= MathF.Floor(u);
                    float sag = slack * 4f * u * (1f - u);
                    float ps = 0.09f + 0.04f * MathF.Sin(MathF.PI * u);
                    o.Add(new Spr(ChainPulse, ax + dx * u, ay + dy * u - sag, ps, ps, 0, e * MathF.Sin(MathF.PI * u)));
                }
        }
    }

    /// <summary>
    /// Globo de plasma: filamentos elétricos saindo do centro até o vidro, se mexendo sem parar.
    /// Conforme a carga sobe, convergem para cima (onde está o raio); na descarga, todos nele.
    /// </summary>
    void PlasmaGlobe(float e, float t, List<Spr> o)
    {
        var (c, st, _) = Storm(t, e);
        float flash = st >= 0f ? 1f - st : 0f;
        o.Add(new Spr(PlasmaCore, 0, 0, 0.55f, 0.55f, t * 30f, Math.Min(1f, 0.45f + 0.15f * MathF.Sin(t * 7f) + 0.3f * c + flash)));
        int fr = (int)MathF.Floor(t * 12f);
        float pull = Math.Min(1f, c * c * 0.85f + flash);
        for (int k = 0; k < 9; k++)
        {
            float baseA = k * 40f + 25f * MathF.Sin(t * (0.6f + 0.13f * k) + k * 1.7f) + t * 9f;
            // Converge para 90° (para cima) pelo caminho mais curto.
            float da = ((90f - baseA) % 360f + 540f) % 360f - 180f;
            float ang = baseA + da * pull * (0.75f + 0.25f * Hash(k * 7));
            float len = 0.36f + 0.05f * MathF.Sin(t * 3f + k);
            float rad = ang * MathF.PI / 180f;
            float mx = MathF.Cos(rad) * len * 0.5f, my = MathF.Sin(rad) * len * 0.5f;
            o.Add(new Spr(Filaments[(fr + k) % Filaments.Length], mx, my, 0.26f, len, ang - 90f, Math.Min(1f, 0.55f + 0.3f * e + 0.4f * flash)));
        }
    }

    /// <summary>Desenha um relâmpago esticado entre dois pontos (textura vertical, base embaixo).</summary>
    /// <summary>Duração da explosão de abate de V Blood (segundos).</summary>
    public const float VBloodBlastDur = 1.9f;

    /// <summary>
    /// Explosão quando a joia absorve um V Blood: clarão, raios girando, três ondas de choque, faíscas
    /// voando e um toque do elemento (estilhaços de gelo, raios, runas, gotas...). a = segundos desde a explosão.
    /// </summary>
    public void VBloodBlast(float a, float t, float gx, float gy, float unit, List<Spr> o)
    {
        if (a < 0f || a > VBloodBlastDur || VbRing < 0) return;
        float Ease(float q) => 1f - (1f - q) * (1f - q) * (1f - q);
        // Implosão rápida antes de explodir (0 a 0.18): a energia se concentra na joia.
        if (a < 0.18f)
        {
            float q = a / 0.18f;
            o.Add(new Spr(VbCore, gx, gy, unit * (2.6f - 1.6f * q), unit * (2.6f - 1.6f * q), 0, 0.4f + 0.6f * q));
            return;
        }
        float b = a - 0.18f;
        // Clarão.
        float fl = Clamp01(1f - b / 0.55f);
        o.Add(new Spr(VbCore, gx, gy, unit * (1.2f + 4.5f * Ease(Clamp01(b / 0.4f))), unit * (1.2f + 4.5f * Ease(Clamp01(b / 0.4f))), 0, fl * fl));
        // Raios girando.
        float rq = Clamp01(b / 0.9f);
        float rs = unit * (1.5f + 4.5f * Ease(Clamp01(b / 0.35f)));
        o.Add(new Spr(VbRays, gx, gy, rs, rs, t * 25f, (1f - rq) * (1f - rq)));
        o.Add(new Spr(VbRays, gx, gy, rs * 0.75f, rs * 0.75f, -t * 40f + 20f, (1f - rq) * 0.7f));
        // Ondas de choque.
        for (int k = 0; k < 3; k++)
        {
            float q = Clamp01((b - k * 0.16f) / (0.85f + k * 0.15f));
            if (q <= 0f || q >= 1f) continue;
            float r = unit * (1.0f + (6.5f - k * 1.2f) * Ease(q));
            o.Add(new Spr(VbRing, gx, gy, r, r, k * 40f, MathF.Pow(1f - q, 1.4f) * (1f - k * 0.2f)));
        }
        // Faíscas voando.
        if (Particle >= 0)
            for (int k = 0; k < 26; k++)
            {
                float q = Clamp01((b - Hash(k * 5) * 0.12f) / (0.9f + 0.5f * Hash(k * 11)));
                if (q <= 0f || q >= 1f) continue;
                float an = k / 26f * MathF.Tau + Hash(k * 17) * 0.4f;
                float d = unit * (0.5f + 4.2f * (0.5f + 0.5f * Hash(k * 23)) * Ease(q));
                float sz = unit * (0.12f + 0.14f * Hash(k * 29)) * (1f - q);
                o.Add(new Spr(Particle, gx + MathF.Cos(an) * d, gy + MathF.Sin(an) * d - unit * 0.6f * q * q, sz, sz, 0, 1f - q));
            }
        // Toque de cada elemento.
        if (Kind == GemArt.Gelo && IceShard.Length > 0)
            for (int k = 0; k < 12; k++)
            {
                float q = Clamp01(b / 1.1f); if (q >= 1f) break;
                float an = k / 12f * MathF.Tau + 0.2f, d = unit * (0.6f + 3.2f * Ease(q) * (0.7f + 0.3f * Hash(k)));
                o.Add(new Spr(IceShard[k % IceShard.Length], gx + MathF.Cos(an) * d, gy + MathF.Sin(an) * d, unit * 0.22f, unit * 0.55f, an * 57.3f - 90f + q * 200f, 1f - q * q));
            }
        else if (Kind == GemArt.Tempestade && Lightning.Length > 0 && b < 0.7f)
        {
            int fr = (int)(t * 20f);
            for (int k = 0; k < 7; k++)
            {
                float an = k / 7f * MathF.Tau + Hash(fr * 3 + k) * 0.6f, l = unit * (2.0f + 2.5f * Hash(fr + k * 7));
                Strike(gx, gy, gx + MathF.Cos(an) * l, gy + MathF.Sin(an) * l, unit * 0.5f, fr + k, 1f - b / 0.7f, o);
            }
        }
        else if (KillRunes.Length > 0)
            for (int k = 0; k < 8; k++)
            {
                float q = Clamp01((b - 0.05f) / 1.3f); if (q >= 1f) break;
                float an = k / 8f * MathF.Tau + q * 1.5f, d = unit * (1.0f + 2.8f * Ease(q));
                o.Add(new Spr(KillRunes[k % KillRunes.Length], gx + MathF.Cos(an) * d, gy + MathF.Sin(an) * d, unit * 0.7f, unit * 0.7f, q * 90f, MathF.Sin(MathF.PI * Clamp01(q * 1.4f))));
            }
        // Brilho que fica pulsando na joia depois.
        if (Halo >= 0)
        {
            float q = Clamp01((b - 0.3f) / 1.4f);
            if (q > 0f && q < 1f) o.Add(new Spr(Halo, gx, gy, unit * (2.0f + 0.3f * MathF.Sin(t * 12f)), unit * (2.0f + 0.3f * MathF.Sin(t * 12f)), 0, MathF.Sin(MathF.PI * q) * 0.8f));
        }
    }

    void Strike(float x0, float y0, float x1, float y1, float w, int frame, float a, List<Spr> o)
    {
        float dx = x1 - x0, dy = y1 - y0, len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.01f || a <= 0f) return;
        float ang = MathF.Atan2(dy, dx) * 180f / MathF.PI - 90f;
        // O relâmpago HQ tem o ziguezague dentro da textura: largura maior para ele aparecer (não vira um traço reto).
        o.Add(new Spr(Lightning[frame % Lightning.Length], (x0 + x1) * 0.5f, (y0 + y1) * 0.5f, Math.Max(w * 2f, len * 0.22f), len, ang, a));
    }

    /// <summary>
    /// Raio vivo: núcleo brilhando conforme carrega, faíscas correndo pelas bordas e,
    /// na descarga, um relâmpago cai na joia (das bobinas, na Lendária) com clarão e onda de choque.
    /// </summary>
    void LiveBolt(float e, float t, float gx, float gy, float s, bool legend, float cy, List<Spr> o)
    {
        var (c, st, cyc) = Storm(t, e);
        int fr = (int)MathF.Floor(t * 14f);
        float flash = st >= 0f ? 1f - st : 0f;
        float k3 = GemFrames.Length > 0 ? 0.35f : 1f;   // 3D: a pedra lapidada aparece por baixo
        o.Add(new Spr(BoltCore, gx, gy, s, s, 0, Math.Min(1f, (0.10f + 0.55f * c + flash) * k3)));
        // Eletricidade correndo por dentro do cristal.
        o.Add(new Spr(BoltVeins[fr % BoltVeins.Length], gx, gy, s, s, 0, Math.Min(1f, (0.25f + 0.6f * e * (0.5f + 0.5f * c) + flash) * k3)));
        // Faíscas nas bordas: encaixado só de vez em quando; ativo sem parar, mais forte carregando.
        float idle = Hash(fr * 7 + 3) > 0.82f ? 0.7f : 0f;
        float sa = Math.Max(idle * (1f - e), e * (0.45f + 0.55f * c));
        o.Add(new Spr(EdgeSparks[fr % EdgeSparks.Length], gx, gy, s * 1.08f, s * 1.08f, 0, Math.Min(1f, sa + flash)));
        if (st >= 0f)
        {
            float a = 1f - st;
            int lf = cyc * 3 + (int)(st * 6f);
            if (legend)
            {
                for (int sd = -1; sd <= 1; sd += 2)
                    Strike(sd * (0.90f + 0.17f), cy + 0.70f, gx + sd * 0.05f, gy + 0.25f * s, 0.30f, lf + sd, a, o);
            }
            else Strike(gx + 0.05f * MathF.Sin(cyc * 3.1f), gy + 1.45f, gx, gy + 0.40f * s, 0.32f, lf, a, o);
            o.Add(new Spr(GemGlow, gx, gy, s * (1.1f + 0.4f * st), s * (1.1f + 0.4f * st), 0, a));
        }
    }

    /// <summary>Gelo Lendário: camada entre a aura e a bola (armadura, redemoinhos, cubo).</summary>
    void GeloLegendMid(float e, float t, float cy, List<Spr> o)
    {
        switch (GeloMode)
        {
            case 5:   // selo de runas: anéis girando em sentidos opostos
            {
                o.Add(new Spr(RuneCircle, 0, cy, 2.55f, 2.55f, -t * 9f, e * 0.8f));
                for (int k = 0; k < 12; k++)
                {
                    float a = (k * 30f - t * 9f) * MathF.PI / 180f;
                    float tw = 0.6f + 0.4f * MathF.Sin(t * 3f + k * 0.9f);
                    o.Add(new Spr(Glyphs[k], MathF.Cos(a) * 1.10f, cy + MathF.Sin(a) * 1.10f, 0.22f, 0.22f, a * 180f / MathF.PI - 90f, e * tw));
                }
                break;
            }
            case 1:   // armadura de gelo em volta da bola
            {
                float b = Beat(t, 66f);
                o.Add(new Spr(Armor, 0, 0, 1.75f * (1f + 0.015f * b), 1.75f * (1f + 0.015f * b), 0, e));
                break;
            }
            case 3:   // dois redemoinhos de neve subindo dos lados, como asas
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    int i = (int)MathF.Floor(t * 9f);
                    float tilt = sd * 24f * MathF.PI / 180f;
                    for (int j = 0; j < 13; j++)
                    {
                        float h = j * 0.095f;
                        float w = 0.14f + 0.05f * j;
                        float wob = 0.05f * MathF.Sin(t * 3.1f + j * 0.8f + sd);
                        float x = sd * 0.55f + MathF.Sin(tilt) * h + wob, y = cy - 0.35f + MathF.Cos(tilt) * h;
                        if ((j & 1) == 0) o.Add(new Spr(Mist, x, y, w * 1.5f, w * 0.9f, -sd * 24f + 90f, e * 0.30f));   // corpo de neve do funil
                        o.Add(new Spr(Tornado[(i + j + (sd > 0 ? 1 : 0)) % Tornado.Length], x, y, w, w * 0.30f, -sd * 24f, e * (0.30f + 0.35f * j / 12f)));
                    }
                }
                break;
        }
    }

    /// <summary>Quadro do morcego batendo as asas (cima, meio, baixo, meio...).</summary>
    int BatFrame(float t, int k)
    {
        if (BatFrames.Length == 0) return M2;
        float f = t * 9f + k * 0.37f; f -= MathF.Floor(f);
        return f < 0.25f ? BatFrames[0] : f < 0.5f ? BatFrames[1] : f < 0.75f ? BatFrames[2] : BatFrames[1];
    }

    // ───────── nível Lendário: traços dos bosses ─────────

    void LegendBack(float e, float t, float gx, float gy, float cy, List<Spr> o)
    {
        // Segunda camada de aura, maior e mais suave.
        o.Add(new Spr(Halo, 0, cy, 3.0f, 3.0f, 0, 0.35f * e * (0.8f + 0.2f * MathF.Sin(t * 1.3f))));
        switch (Kind)
        {
            case GemArt.Sangue:      // chifres: desenhados depois da escuridão (ver Frame)
                break;
            case GemArt.Tempestade when Tesla3D >= 0:   // 3D: bobinas desenhadas em TeslaCoils (sempre visíveis)
                break;
            case GemArt.Tempestade:  // duas bobinas de Tesla dos lados, estalando no topo
            {
                var (c, _, _) = Storm(t, e);
                int fr = (int)MathF.Floor(t * 14f);
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    // Arco contínuo da esfera da bobina até o vidro do globo (alimentando a joia).
                    float tx = sd * (0.90f + 0.17f), ty = cy + 0.70f;
                    float ex = sd * 0.40f, ey = 0.22f;
                    Strike(tx, ty, ex, ey, 0.20f + 0.08f * c, fr + (sd > 0 ? 7 : 0), e * (0.75f + 0.25f * MathF.Sin(t * 20f + sd)), o);
                    o.Add(new Spr(Tesla, sd * 0.90f, cy + 0.10f, 0.72f, 1.55f, -sd * 16f, e));
                    // Energia subindo pelos anéis, de baixo para cima (mais rápida com a carga).
                    float up = t * (1.2f + 2.5f * c) + (sd > 0 ? 0.5f : 0f);
                    for (int k = 0; k < 3; k++)
                    {
                        float ph = up - k * 0.28f; ph -= MathF.Floor(ph);
                        float ga = MathF.Max(0f, 1f - ph * 2.2f);
                        o.Add(new Spr(CoilRings[k], sd * 0.90f, cy + 0.10f, 0.72f, 1.55f, -sd * 16f, e * Math.Min(1f, 0.05f + 0.2f * c + 0.9f * ga)));
                    }
                    // Arcos pequenos dançando no anel do topo (mais com a carga).
                    for (int k = 0; k < 2; k++)
                    {
                        if (Hash(fr * 11 + k * 5 + sd * 3) > 0.35f + 0.6f * c) continue;
                        float ang = Hash(fr * 13 + k + sd) * MathF.Tau;
                        float l = 0.14f + 0.18f * c;
                        Strike(sd * (0.90f + 0.17f), cy + 0.70f, sd * (0.90f + 0.17f) + MathF.Cos(ang) * l, cy + 0.70f + MathF.Sin(ang) * l * 0.8f, 0.10f, fr + k, e, o);
                    }
                }
                break;
            }
            case GemArt.Caos:        // asas de penas pretas batendo e juba desgrenhada em chamas
            {
                float flap = MathF.Sin(t * 2.0f);
                var (ch, _, _) = Combust(t, e);
                if (WingL >= 0)
                    for (int sd = -1; sd <= 1; sd += 2)
                        o.Add(new Spr(sd < 0 ? WingL : WingR, sd * 0.70f, cy + 0.26f + 0.05f * flap, 1.45f, 1.45f * (1f - 0.08f * flap), sd * -10f * flap, e));
                // Selo: um círculo mágico atrás da bola que se abre quando ela escapa e se fecha quando volta.
                if (HoleTex >= 0) { }   // buraco negro: desenhado em Frame (fica sempre, mesmo encaixada)
                else if (ChaosCircle >= 0)
                {
                    float esc = Clamp01(_esc * 1.6f);
                    float cs = 1.3f + 1.2f * esc;
                    o.Add(new Spr(ChaosCircle, 0, cy, cs, cs, t * 18f, e * (0.35f + 0.65f * esc)));
                    o.Add(new Spr(ChaosCircle, 0, cy, cs * 0.72f, cs * 0.72f, -t * 26f + 20f, e * (0.25f + 0.6f * esc)));
                }
                else o.Add(new Spr(A1, 0, cy, 1.9f + 0.2f * ch, 1.9f + 0.2f * ch, t * 25f, e * 0.8f));
                break;
            }
            case GemArt.Gelo when GeloMode == 6:   // asas: desenhadas em Frame (fechadas em volta do bloco / abertas)
                if (CBat.Length > 0) BatSwarm(e, t, cy, false, o);   // bando de morceguinhos de cristal: metade de trás
                break;
            case GemArt.Gelo when GeloMode != 0:   // véu espectral discreto (o resto vem em GeloLegendMid)
                o.Add(new Spr(M1, 0, cy, 2.7f, 2.7f, 8f * MathF.Sin(t * 0.7f), e * 0.45f));
                o.Add(new Spr(M2, 0, cy, 2.5f, 2.5f, -10f * MathF.Sin(t * 0.9f + 1f), e * 0.40f));
                break;
            case GemArt.Gelo:        // aurora boreal, coroa de geleira e véu espectral
                o.Add(new Spr(AuroraA, 0.10f * MathF.Sin(t * 0.5f), cy + 0.95f, 2.8f, 1.1f * (1f + 0.06f * MathF.Sin(t * 0.8f)), 0, e * (0.55f + 0.3f * MathF.Sin(t * 0.7f))));
                o.Add(new Spr(AuroraB, -0.12f * MathF.Sin(t * 0.4f + 1f), cy + 1.0f, 2.6f, 1.0f, 0, e * (0.55f + 0.3f * MathF.Sin(t * 0.9f + 2f))));
                o.Add(new Spr(M1, 0, cy, 2.7f, 2.7f, 8f * MathF.Sin(t * 0.7f), e * 0.45f));
                o.Add(new Spr(M2, 0, cy, 2.5f, 2.5f, -10f * MathF.Sin(t * 0.9f + 1f), e * 0.40f));
                o.Add(new Spr(Glacier, 0, cy + 0.02f, 2.15f, 2.15f, 0, e));
                break;
            case GemArt.Corrompida:
                if (MegaraMode == 2)
                {
                    // Tendrils de simbionte: cada um sai de trás da bola e se contorce sozinho.
                    int[] tex = { M4, M5, M6 };
                    for (int k = 0; k < 8; k++)
                    {
                        float baseAng = k * 45f + 22.5f + (Hash(k * 29 + 3) - 0.5f) * 26f;   // irregular, orgânico
                        float sway = 11f * MathF.Sin(t * 1.3f + k * 1.7f) + 5f * MathF.Sin(t * 2.9f + k);
                        float ang = (baseAng + sway) * MathF.PI / 180f;
                        float len = (0.80f + 0.50f * Hash(k * 13 + 5)) * (1f + 0.08f * MathF.Sin(t * 1.9f + k * 2.3f)) * e;
                        float wid = len * 0.55f;
                        // Centro da peça = base (perto da borda da bola) + metade do comprimento na direção do tentáculo.
                        float dx = -MathF.Sin(ang), dy = MathF.Cos(ang);
                        float bx = dx * 0.30f, by = cy + dy * 0.30f;
                        o.Add(new Spr(TentTex(k % 3, t + k * 0.53f, e), bx + dx * len * 0.5f, by + dy * len * 0.5f, wid * 1.3f, len, baseAng + sway, e));
                        // Veneno pingando da ponta.
                        float u = t / 1.6f + Hash(k * 41 + 9); int cyc = (int)MathF.Floor(u); float p = u - cyc;
                        float tx = bx + dx * len * 0.93f, ty = by + dy * len * 0.93f;
                        float dsz = p < 0.3f ? 0.05f + 0.05f * p / 0.3f : 0.10f;
                        float fy = p < 0.3f ? 0f : Sq((p - 0.3f) / 0.7f) * 0.55f;
                        o.Add(new Spr(Venom, tx, ty - fy - dsz * 0.3f, dsz, dsz * 1.3f, 0, e * (p > 0.8f ? (1f - p) / 0.2f : 1f)));
                    }
                    // Olhinhos se abrindo e fechando na escuridão (no 3D vão na frente da névoa, ver LegendEyes).
                    if (BallFrames.Length == 0) LegendEyes(e, t, cy, o);
                }
                break;
            case GemArt.Luz:
                switch (LuzMode)
                {
                    case 2:   // mandala de luz girando atrás
                        o.Add(new Spr(M4, gx, gy, 2.35f, 2.35f, t * 6f, e * (0.85f + 0.15f * MathF.Sin(t * 2f))));
                        break;
                    case 4:   // coroa solar pulsando
                    {
                        float p = 1f + 0.06f * MathF.Sin(t * 2.6f);
                        o.Add(new Spr(M7, gx, gy, 2.5f * p, 2.5f * p, t * 4f, e));
                        o.Add(new Spr(M7, gx, gy, 2.0f / p, 2.0f / p, -t * 6f + 11f, e * 0.6f));
                        break;
                    }
                    case 6:   // fusão: coroa solar no núcleo + mandala girando em volta
                    {
                        float p = 1f + 0.05f * MathF.Sin(t * 2.6f);
                        o.Add(new Spr(M7, gx, gy, 2.15f * p, 2.15f * p, t * 4f, e * 0.75f));
                        o.Add(new Spr(M4, gx, gy, 2.35f, 2.35f, t * 6f, e * (0.7f + 0.15f * MathF.Sin(t * 2f))));
                        break;
                    }
                    case 5:   // rosácea de vitral grande, com a luz atravessando
                        o.Add(new Spr(M1, gx, gy, 2.05f, 2.05f, t * 5f, e * 0.95f));
                        break;
                    default:  // rosácea discreta (prisma e esferas)
                        o.Add(new Spr(M1, gx, gy, 1.45f, 1.45f, t * 8f, e * 0.45f));
                        break;
                }
                break;
        }
    }

    void LegendFront(float e, float t, float cy, List<Spr> o)
    {
        if (Kind == GemArt.Gelo && CBat.Length > 0) BatSwarm(e, t, cy, true, o);   // metade da frente
        if (Kind == GemArt.Caos && Feather >= 0)
        {
            // Penas pretas caindo das asas e queimando em fogo roxo.
            for (int k = 0; k < 5; k++)
            {
                float u = t / 3.0f + k / 5f; int cyc = (int)MathF.Floor(u); u -= cyc;
                float sd = (k & 1) == 0 ? -1f : 1f;
                float x = sd * (0.7f + 0.5f * Hash(k * 7 + cyc)) + 0.12f * MathF.Sin(u * 9f + k);
                float y = cy + 0.7f - u * 1.5f;
                float a = e * Math.Min(1f, u * 6f) * (1f - u);
                o.Add(new Spr(Feather, x, y, 0.13f, 0.30f, 40f * MathF.Sin(u * 7f + k) + sd * 30f, a));
            }
        }
        if (Kind == GemArt.Gelo && GeloMode == 6 && CBat.Length == 0)
        {
            // Mandíbula de gelo: abre devagar e morde de repente; o bloco fica dentro da boca.
            float u = t / 3.4f; u -= MathF.Floor(u);
            float open = u < 0.75f ? 0.5f - 0.5f * MathF.Cos(u / 0.75f * MathF.PI) : 1f - Sq((u - 0.75f) / 0.25f);
            float gap = 0.03f + 0.12f * open;
            o.Add(new Spr(JawTop, 0, cy + 0.72f + gap, 2.0f, 2.0f, 0, e));
            o.Add(new Spr(JawBottom, 0, cy - 0.60f - gap, 2.0f, 2.0f, 0, e));
        }
        switch (Kind)
        {
            case GemArt.Luz:
            {
                float gy = cy * 2f;
                if (LuzMode == 1)       // prisma flutuante abrindo a luz em arco-íris
                {
                    float bob = 0.035f * MathF.Sin(t * 1.8f);
                    o.Add(new Spr(M3, 0.05f, gy + 0.70f + bob, 1.55f, 0.78f, 4f * MathF.Sin(t * 0.9f), e * (0.9f + 0.1f * MathF.Sin(t * 3f))));
                }
                else if (LuzMode == 6)  // esferas correndo sobre o anel externo da mandala
                {
                    const float R = 1.08f;   // raio do anel externo da mandala (2.35 x 0.92 / 2)
                    for (int k = 0; k < 3; k++)
                    {
                        float a = t * 0.9f + k * MathF.Tau / 3f;
                        float ox = MathF.Cos(a) * R, oy = gy + MathF.Sin(a) * R;
                        float tx = -MathF.Sin(a), ty = MathF.Cos(a);
                        o.Add(new Spr(M6, ox - tx * 0.36f, oy - ty * 0.36f, 0.85f, 0.30f, MathF.Atan2(ty, tx) * 180f / MathF.PI, e));
                        o.Add(new Spr(M5, ox, oy, 0.40f, 0.40f, 0, e));
                    }
                }
                else if (LuzMode == 3)  // três esferas de luz em órbita, com rastro de cometa
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float a = t * 1.1f + k * MathF.Tau / 3f;
                        float ox = MathF.Cos(a) * 0.86f, oy = gy * 0.5f + MathF.Sin(a) * 0.86f * 0.55f;
                        float tang = (a + MathF.PI / 2f) * 180f / MathF.PI;     // direção do movimento
                        float tx = -MathF.Sin(a) * 0.86f, ty = MathF.Cos(a) * 0.86f * 0.55f;
                        float tl = MathF.Sqrt(tx * tx + ty * ty);
                        float back = 0.40f;
                        o.Add(new Spr(M6, ox - tx / tl * back, oy - ty / tl * back, 0.95f, 0.34f, MathF.Atan2(ty, tx) * 180f / MathF.PI, e));
                        o.Add(new Spr(M5, ox, oy, 0.46f, 0.46f, 0, e));
                    }
                }
                break;
            }
            case GemArt.Sangue:      // morcegos agora saem de trás da gola (ver Frame)
                for (int k = 0; k < 0; k++)
                {
                    float speed = 1.4f + 0.9f * Hash(k * 7 + 1);
                    float ang = t * speed + k * 2.39996f;                 // ângulo áureo: espalha bem
                    float r = 0.95f + 0.40f * Hash(k * 11 + 3) + 0.06f * MathF.Sin(t * 2.3f + k);
                    float rise = (Hash(k * 5 + 9) - 0.5f) * 0.6f + 0.1f * MathF.Sin(t * 1.7f + k);
                    float sz = 0.20f + 0.14f * Hash(k * 13 + 2);
                    float tilt = MathF.Cos(ang) * 20f;
                    o.Add(new Spr(BatFrame(t, k), MathF.Cos(ang) * r, cy + rise + MathF.Sin(ang) * r * 0.5f, sz * 1.4f, sz, tilt, e * (0.7f + 0.3f * Hash(k))));
                }
                break;
            case GemArt.Corrompida:  // ouroboros: a serpente mordendo a própria cauda, girando em volta da bola
                if (MegaraMode == 1)
                    o.Add(new Spr(M3, 0, cy, 2.05f, 2.05f, -t * 12f, e));
                break;
        }
    }

    /// <summary>Fragmentos de cristal orbitando (a partir da Radiante).</summary>
    void Shards(float e, float t, float cy, List<Spr> o)
    {
        for (int k = 0; k < 3; k++)
        {
            float ang = t * 1.2f + k * MathF.Tau / 3f;
            o.Add(new Spr(Shard, MathF.Cos(ang) * 0.68f, cy + MathF.Sin(ang) * 0.68f * 0.6f, 0.15f, 0.24f, t * 90f + k * 40f, e * 0.95f));
        }
    }

    const float R = 0.47f; // raio da bola

    void AuraBack(float e, float t, float gx, float gy, float cy, List<Spr> o)
    {
        float pulse = MathF.Sin(t * 2.4f);
        switch (Kind)
        {
            case GemArt.Luz:
                // Buraco branco: halo curto e os raios bem mais fracos (o disco é transparente e a aura lavava tudo).
                o.Add(new Spr(Halo, gx, gy, 2.0f * (1 + 0.07f * pulse), 2.0f * (1 + 0.07f * pulse), 0, e * (0.40f + 0.10f * pulse)));
                o.Add(new Spr(A1, gx, gy, 2.8f, 2.8f, -t * 10f, e * 0.30f));
                break;

            case GemArt.Sangue:
                // Escuridão negro-avermelhada "apagando" o fundo, com brilho de sangue.
                o.Add(new Spr(A1, 0, cy, 2.9f, 2.9f, t * 5f, e * 0.95f));
                {
                    float hb = Heart(t, e);
                    float hs = 2.0f * (1f + 0.07f * hb);
                    o.Add(new Spr(Halo, 0, cy, hs, hs, 0, e * (0.55f + 0.35f * hb)));
                }
                // Anéis vermelhos se expandindo, como o aviso do enxame.
                for (int k = 0; k < 3; k++)
                {
                    float u = t / 2.1f + k / 3f; u -= MathF.Floor(u);
                    float sz = 0.9f + 1.8f * u;
                    o.Add(new Spr(A2, 0, cy, sz, sz, 0, e * (1f - u) * Math.Min(1f, u * 6f)));
                }
                break;

            case GemArt.Gelo when GeloMode == 6 && CBat.Length > 0:
            {
                // Morcego de cristal: frio em volta respirando, e a cada batida de asa uma onda de geada sai dele.
                float wb = WingBeat(t, e);
                o.Add(new Spr(Halo, 0, cy, 2.0f * (1f + 0.05f * wb), 2.0f * (1f + 0.05f * wb), 0, e * (0.45f + 0.30f * wb)));
                float u = t * 3.4f / MathF.Tau - 0.5f; u -= MathF.Floor(u);
                float sz = 0.9f + 1.6f * MathF.Sqrt(u);
                o.Add(new Spr(FrostRing, 0, cy + 0.15f * e, sz, sz * 0.92f, 0, e * (1f - u) * Math.Min(1f, u * 10f) * 0.8f));
                for (int k = 0; k < 6; k++)
                {
                    float m = t / 3.4f + k / 6f; int cyc = (int)MathF.Floor(m); m -= cyc;
                    float x = (Hash(k * 13 + cyc * 7) - 0.5f) * 1.3f;
                    o.Add(new Spr(Mist, x, cy - 0.35f - m * 0.95f, 0.8f + 0.6f * m, 0.45f + 0.3f * m, 0, e * 0.5f * MathF.Sin(MathF.PI * m)));
                }
                o.Add(new Spr(Mist, 0.12f * MathF.Sin(t * 0.6f), cy - 0.66f, 2.6f, 0.9f, 0, e * 0.55f));
                break;
            }
            case GemArt.Gelo when GeloMode == 6:
            {
                float hb = FrozenHeart(t, e);
                o.Add(new Spr(Halo, 0, cy, 2.0f * (1f + 0.06f * hb), 2.0f * (1f + 0.06f * hb), 0, e * (0.5f + 0.35f * hb)));
                // Onda de geada saindo a cada batida (mistura os dois ritmos conforme acorda).
                for (int r = 0; r < 2; r++)
                {
                    float bpm = r == 0 ? 34f : 74f, wgt = r == 0 ? 1f - e : e;
                    float u = t * bpm / 60f - 0.04f; u -= MathF.Floor(u);
                    float sz = 0.95f + 1.7f * MathF.Sqrt(u);
                    o.Add(new Spr(FrostRing, 0, cy, sz, sz, 0, e * wgt * (1f - u) * Math.Min(1f, u * 8f)));
                }
                // Frio de túmulo: névoa escorrendo para baixo da bola.
                for (int k = 0; k < 6; k++)
                {
                    float u = t / 3.4f + k / 6f; int cyc = (int)MathF.Floor(u); u -= cyc;
                    float x = (Hash(k * 13 + cyc * 7) - 0.5f) * 1.3f;
                    o.Add(new Spr(Mist, x, cy - 0.35f - u * 0.95f, 0.8f + 0.6f * u, 0.45f + 0.3f * u, 0, e * 0.55f * MathF.Sin(MathF.PI * u)));
                }
                o.Add(new Spr(Mist, 0.12f * MathF.Sin(t * 0.6f), cy - 0.66f, 2.6f, 0.9f, 0, e * 0.6f));
                break;
            }
            case GemArt.Gelo when GeloMode == 5:
            {
                o.Add(new Spr(Halo, 0, cy, 2.0f, 2.0f, 0, e * (0.6f + 0.15f * pulse)));
                o.Add(new Spr(Mist, 0.12f * MathF.Sin(t * 0.6f), cy - 0.62f, 2.6f, 0.95f, 0, e * 0.6f));
                // Círculo de runas em volta da bola, acendendo uma por uma.
                o.Add(new Spr(RuneCircle, 0, cy, 1.75f, 1.75f, t * 6f, e * 0.75f));
                float u = t / 2.6f; u -= MathF.Floor(u);
                int lit = (int)(u * 10f);                       // 8 acendem, depois todas brilham e apagam juntas
                float fadeAll = u > 0.8f ? 1f - (u - 0.8f) / 0.2f : 1f;
                for (int k = 0; k < 8; k++)
                {
                    float a = (90f - k * 45f + t * 6f) * MathF.PI / 180f;
                    float on = k < lit ? 1f : 0f;
                    float ga = e * (0.25f + 0.75f * on * fadeAll);
                    o.Add(new Spr(Glyphs[k], MathF.Cos(a) * 0.74f, cy + MathF.Sin(a) * 0.74f, 0.20f, 0.20f, a * 180f / MathF.PI - 90f, ga));
                }
                break;
            }
            case GemArt.Gelo when GeloMode == 1:
            {
                float b = Beat(t, 66f);
                o.Add(new Spr(Halo, 0, cy, 2.0f * (1f + 0.07f * b), 2.0f * (1f + 0.07f * b), 0, e * (0.55f + 0.35f * b)));
                // Um anel de geada sai a cada batida.
                float bp = t * 66f / 60f; float u = bp - MathF.Floor(bp);
                o.Add(new Spr(FrostRing, 0, cy, 1.0f + 1.6f * u, 1.0f + 1.6f * u, 0, e * (1f - u)));
                o.Add(new Spr(Mist, 0.12f * MathF.Sin(t * 0.6f), cy - 0.62f, 2.6f, 0.95f, 0, e * 0.7f));
                break;
            }
            case GemArt.Gelo when GeloMode == 3:
                o.Add(new Spr(Halo, 0, cy, 2.1f, 2.1f, 0, e * (0.65f + 0.15f * pulse)));
                o.Add(new Spr(Wind, 0, cy, 2.5f, 2.5f, -t * 140f, e * 0.8f));
                o.Add(new Spr(Wind, 0, cy, 2.0f, 2.0f, -t * 210f + 70f, e * 0.6f));
                break;
            case GemArt.Gelo when GeloMode == 4:
                o.Add(new Spr(Halo, 0, cy, 2.0f, 2.0f, 0, e * (0.6f + 0.15f * pulse)));
                o.Add(new Spr(Mist, 0.12f * MathF.Sin(t * 0.6f), cy - 0.62f, 2.6f, 0.95f, 0, e * 0.8f));
                o.Add(new Spr(Mist, -0.15f * MathF.Sin(t * 0.45f + 1f), cy - 0.70f, 2.2f, 0.8f, 180f, e * 0.55f));
                break;
            case GemArt.Gelo:
            {
                o.Add(new Spr(Halo, 0, cy, 2.1f, 2.1f, 0, e * (0.7f + 0.15f * pulse)));
                // Anéis de geada se espalhando.
                for (int k = 0; k < 2; k++)
                {
                    float u = t / 3.0f + k * 0.5f; u -= MathF.Floor(u);
                    float sz = 1.0f + 1.6f * u;
                    o.Add(new Spr(FrostRing, 0, cy, sz, sz, k * 17f, e * (1f - u) * Math.Min(1f, u * 5f)));
                }
                // Névoa gelada rolando por baixo.
                o.Add(new Spr(Mist, 0.12f * MathF.Sin(t * 0.6f), cy - 0.62f, 2.6f, 0.95f, 0, e * 0.85f));
                o.Add(new Spr(Mist, -0.15f * MathF.Sin(t * 0.45f + 1f), cy - 0.70f, 2.2f, 0.8f, 180f, e * 0.6f));
                break;
            }

            case GemArt.Corrompida:
            {
                // Miasma venenoso respirando: fumaça roxa em duas camadas e halo que incha e murcha.
                float br = Breath(t, e);
                o.Add(new Spr(A1, 0, cy, 2.7f * (1f + 0.06f * br), 2.7f * (1f + 0.06f * br), t * 7f, e * 0.95f));
                o.Add(new Spr(A2, 0, cy, 2.3f * (1f + 0.08f * br), 2.3f * (1f + 0.08f * br), -t * 11f, e * (0.6f + 0.35f * br)));
                o.Add(new Spr(Halo, 0, cy, 2.0f * (1f + 0.08f * br), 2.0f * (1f + 0.08f * br), 0, e * (0.45f + 0.35f * br)));
                break;
            }

            case GemArt.Caos:
            {
                var (ch, bu, _) = Combust(t, e);
                float hk = EnergyOrb ? 0.35f : 1f;   // singularidade: halo e fumaça atrás apareciam pelo disco e lavavam tudo
                if (!EnergyOrb) o.Add(new Spr(Smoke, 0, cy + 0.15f, 2.7f, 2.7f, t * 4f, e * 0.9f));
                o.Add(new Spr(Halo, 0, cy, 2.1f * (1f + 0.08f * ch), 2.1f * (1f + 0.08f * ch), 0, e * (0.45f + 0.35f * ch) * hk));
                if (bu >= 0f)
                {
                    float sz = 1.0f + 2.0f * MathF.Sqrt(bu);
                    o.Add(new Spr(Shock, 0, cy, sz, sz, 0, e * (1f - bu)));
                    o.Add(new Spr(Halo, 0, cy, 2.6f, 2.6f, 0, e * 0.8f * (1f - bu) * hk));
                }
                float u = t * 7f;
                int i = (int)MathF.Floor(u) % 3;
                float f = u - MathF.Floor(u);
                int[] fire = { A1, A2, A3 };
                float fl = 1f + 0.03f * MathF.Sin(t * 13f);
                float fs = 2.1f + 0.4f * ch;
                if (EnergyOrb) break;   // singularidade: o fogo atrás aparecia pelo disco e lavava tudo
                o.Add(new Spr(fire[i], 0, cy + 0.10f, fs, fs * fl, 0, e * (1f - f)));
                o.Add(new Spr(fire[(i + 1) % 3], 0, cy + 0.10f, fs, fs * fl, 0, e * f));
                break;
            }

            case GemArt.Tempestade:
            {
                var (sc, ss, _) = Storm(t, e);
                o.Add(new Spr(Halo, 0, cy, 2.0f * (1f + 0.08f * sc), 2.0f * (1f + 0.08f * sc), 0, e * (0.45f + 0.3f * sc + 0.15f * MathF.Sin(t * 9f) * MathF.Sin(t * 5.3f))));
                if (ss >= 0f)
                {
                    float sz = 1.6f + 1.4f * MathF.Sqrt(ss);
                    o.Add(new Spr(Halo, 0, cy, sz, sz, 0, e * 0.9f * (1f - ss)));
                }
                // Arcos pulando da bola para pontos em volta (mais frequentes com a carga).
                if (Lightning.Length > 0)
                {
                    int tk = (int)MathF.Floor(t * 9f);
                    for (int j = 0; j < 3; j++)
                    {
                        if (Hash(tk * 19 + j * 7) > 0.25f + 0.55f * sc) continue;
                        float a = Hash(tk * 23 + j) * MathF.Tau;
                        float r1 = 0.85f + 0.35f * Hash(tk * 5 + j);
                        float r0 = EnergyOrb ? 0.90f : 0.46f;   // esfera de energia: saem do anel
                        if (EnergyOrb) r1 += 0.55f;
                        Strike(MathF.Cos(a) * r0, MathF.Sin(a) * r0, MathF.Cos(a + 0.25f) * r1 * 0.85f, MathF.Sin(a + 0.25f) * r1 * 0.85f, 0.13f, tk + j, e * 0.9f, o);
                    }
                }
                break;
            }
        }
    }

    void AuraFront(float e, float t, int level, List<Spr> o)
    {
        int more = level >= Lustrosa ? 1 : 0;
        switch (Kind)
        {
            case GemArt.Luz:     // brilhos em estrela piscando em volta
                for (int k = 0, n = 7 + 3 * more; k < n; k++)
                {
                    float u = t / 1.6f + k / (float)n;
                    int cyc = (int)MathF.Floor(u);
                    float p = u - cyc;
                    float ang = Hash(k * 37 + cyc * 11) * MathF.Tau;
                    float r = 0.55f + 0.45f * Hash(k * 19 + cyc * 7);
                    float tw = MathF.Sin(MathF.PI * p);
                    float sz = (0.16f + 0.14f * Hash(k * 5 + cyc)) * tw;
                    o.Add(new Spr(Particle, MathF.Cos(ang) * r, MathF.Sin(ang) * r + 0.15f, sz, sz, 0, e * tw));
                }
                break;

            case GemArt.Sangue:  // orbes de morcegos convergindo + gotas pingando
                for (int k = 0; k < 3; k++)
                {
                    float u = t / 1.7f + k / 3f;
                    int cyc = (int)MathF.Floor(u);
                    float p = u - cyc;
                    float ang = (Hash(k * 53 + cyc * 17) * 2f - 1f) * MathF.PI;
                    float r = 1.35f * (1f - p * p);
                    float sz = 0.46f + 0.08f * MathF.Sin(t * 12f + k);
                    float a = Math.Min(1f, p / 0.15f) * (p > 0.85f ? (1f - p) / 0.15f : 1f);
                    float bx = MathF.Cos(ang) * r, by = 0.1f + MathF.Sin(ang) * r;
                    o.Add(new Spr(Halo, bx, by, sz * 0.9f, sz * 0.9f, 0, e * a * 0.55f));
                    o.Add(new Spr(BatFrame(t, k + 7), bx, by, sz * 0.95f, sz * 0.68f, MathF.Cos(ang) * 15f, e * a));
                }
                goto case 1000;
            case 1000:
                for (int k = 0, n = 5 + 2 * more; k < n; k++)
                {
                    float u = t / 1.8f + k / (float)n;
                    int cyc = (int)MathF.Floor(u);
                    float p = u - cyc;
                    float rx = (Hash(k * 31 + cyc * 7) - 0.5f) * 0.5f;
                    float y0 = -MathF.Sqrt(R * R - rx * rx) + 0.03f;
                    float y = p < 0.25f ? y0 : y0 - Sq((p - 0.25f) / 0.75f) * 0.75f;
                    float sz = p < 0.25f ? 0.06f + 0.10f * (p / 0.25f) : 0.16f;
                    float a = Math.Min(1f, p / 0.1f) * (p > 0.7f ? 1f - (p - 0.7f) / 0.3f : 1f);
                    o.Add(new Spr(Particle, rx, y - sz * 0.3f, sz, sz * 1.25f, 0, e * a));
                }
                break;

            case GemArt.Gelo when GeloMode == 3:   // lâminas de neve girando rápido
                for (int k = 0, n = 10 + 3 * more; k < n; k++)
                {
                    float h = Hash(k * 7 + 2);
                    float ang = k * 2.39996f + t * (2.6f + 1.4f * h);
                    float r = 0.62f + 0.45f * Hash(k * 3 + 1) + 0.05f * MathF.Sin(t * 3f + k);
                    float sz = 0.20f + 0.14f * h;
                    o.Add(new Spr(Blade, MathF.Cos(ang) * r, 0.1f + MathF.Sin(ang) * r * 0.6f, sz, sz * 0.45f,
                        ang * 180f / MathF.PI + 90f, e * (0.6f + 0.4f * MathF.Sin(ang + 1f))));
                }
                break;
            case GemArt.Gelo when GeloMode == 6 && CBat.Length > 0:
            {
                // Neve caindo devagar + lascas de gelo que se soltam das asas a cada batida e caem girando.
                for (int k = 0, n = 8 + 4 * more; k < n; k++)
                {
                    float u = Frac(t * (0.10f + 0.06f * Hash(k)) + Hash(k + 3));
                    float x = (Hash(k * 11 + 5) - 0.5f) * 2.0f + 0.08f * MathF.Sin(t * 1.3f + k);
                    float sz = 0.07f + 0.06f * Hash(k + 11);
                    o.Add(new Spr(Flake, x, 1.0f - u * 2.0f, sz, sz, t * 40f + k * 30f, e * MathF.Sin(MathF.PI * u) * 0.8f));
                }
                float lift = 0.30f * e;
                for (int k = 0; k < 6; k++)
                {
                    float ph = t * 3.4f / MathF.Tau - 0.5f + k * 0.07f; int cyc = (int)MathF.Floor(ph); float u = ph - cyc;
                    if (Hash(cyc * 5 + k) < 0.35f) continue;
                    float side = (k % 2 == 0) ? -1f : 1f;
                    float x0 = side * (0.25f + 0.30f * Hash(k * 7 + cyc)), y0 = lift + 0.05f - 0.25f * Hash(k * 3 + cyc * 11);
                    float x = x0 + side * u * 0.15f, y = y0 - u * u * 0.9f;
                    float sz = (0.06f + 0.04f * Hash(k + cyc)) * (1f - u * 0.5f);
                    o.Add(new Spr(Glint >= 0 ? Flake : Flake, x, y, sz, sz, t * 300f * side + k * 40f, e * (1f - u) * 0.9f));
                }
                break;
            }
            case GemArt.Gelo when GeloMode != 0:   // neve caindo devagar
                for (int k = 0, n = 10 + 4 * more; k < n; k++)
                {
                    float u = Frac(t * (0.10f + 0.06f * Hash(k)) + Hash(k + 3));
                    float x = (Hash(k * 11 + 5) - 0.5f) * 2.0f + 0.08f * MathF.Sin(t * 1.3f + k);
                    float y = 1.0f - u * 2.0f;
                    float sz = 0.08f + 0.07f * Hash(k + 11);
                    o.Add(new Spr(Flake, x, y, sz, sz, t * 40f + k * 30f, e * MathF.Sin(MathF.PI * u) * 0.9f));
                }
                break;
            case GemArt.Gelo:    // nevasca: flocos num redemoinho de vento
                for (int k = 0, n = 12 + 4 * more; k < n; k++)
                {
                    float h = Hash(k * 7 + 2);
                    float u = Frac(t * (0.22f + 0.12f * h) + Hash(k + 3));        // cada floco entra em espiral e sai
                    float ang = k * 2.39996f + t * (1.4f + 0.8f * h) + u * 3f;
                    float r = 1.25f - 0.65f * u + 0.05f * MathF.Sin(t * 2f + k);
                    float sz = (0.10f + 0.09f * Hash(k + 11)) * (0.8f + 0.4f * MathF.Sin(ang));
                    float a = MathF.Sin(MathF.PI * u);
                    o.Add(new Spr(Flake, MathF.Cos(ang) * r, 0.1f + MathF.Sin(ang) * r * 0.55f, sz, sz, t * 70f + k * 30f, e * a * 0.95f));
                }
                break;

            case GemArt.Corrompida: // bolhas subindo e estourando
                for (int k = 0, n = 6 + 3 * more; k < n; k++)
                {
                    float u = t / 2.2f + k / (float)n;
                    int cyc = (int)MathF.Floor(u);
                    float p = u - cyc;
                    float x0 = (Hash(k * 17 + cyc * 5) - 0.5f) * 0.95f;
                    float y0 = -0.05f + Hash(k * 23 + cyc * 3) * 0.3f;
                    float sz = (0.08f + 0.07f * Hash(k * 5 + cyc)) * (0.6f + 0.4f * p);
                    float a = Math.Min(1f, p / 0.12f) * (p > 0.85f ? 1f - (p - 0.85f) / 0.15f : 1f);
                    // Estoura no fim: incha rápido e some.
                    float pop = p > 0.85f ? 1f + (p - 0.85f) / 0.15f * 0.8f : 1f;
                    o.Add(new Spr(Particle, x0 + 0.06f * MathF.Sin(t * 3f + k), 0.25f + y0 + p * 0.75f, sz * pop, sz * pop, 0, e * a));
                }
                if (Rivulet >= 0)
                {
                    // 3D: filetes de veneno escorrem pela gosma até a borda de baixo, a gota incha e cai.
                    for (int k = 0, n = 4 + more; k < n; k++)
                    {
                        float u = t / 2.6f + k / (float)n; int cyc = (int)MathF.Floor(u); float p = u - cyc;
                        float rx = (Hash(k * 31 + cyc * 7) - 0.5f) * 0.5f;
                        float y0 = -MathF.Sqrt(0.2209f - rx * rx) + 0.03f;
                        float sx = rx * 0.55f + (Hash(k * 11 + cyc * 3) - 0.5f) * 0.12f, sy = -0.02f - 0.12f * Hash(k * 7 + cyc);
                        float run = Math.Min(1f, p / 0.35f); run = 1f - (1f - run) * (1f - run);
                        float hx = sx + (rx - sx) * run, hy = sy + (y0 - sy) * run;
                        // A cauda vai secando de cima para baixo depois que a gota sai.
                        float dry = Math.Clamp((p - 0.40f) / 0.45f, 0f, 1f);
                        float tx2 = sx + (hx - sx) * dry, ty2 = sy + (hy - sy) * dry;
                        if (dry < 0.98f) Strand(Rivulet, hx, hy, tx2, ty2, 0.055f + 0.02f * Hash(k), e * (1f - dry * dry), o);
                        float y = p < 0.50f ? y0 : y0 - Sq((p - 0.50f) / 0.50f) * 0.7f;
                        float sz = p < 0.35f ? 0f : p < 0.50f ? 0.05f + 0.08f * ((p - 0.35f) / 0.15f) : 0.13f;
                        float a = p > 0.8f ? 1f - (p - 0.8f) / 0.2f : 1f;
                        if (sz > 0f) o.Add(new Spr(Venom, rx, y - sz * 0.3f, sz, sz * 1.25f, 0, e * a));
                    }
                }
                else for (int k = 0, n = 4 + more; k < n; k++)       // gotas de veneno pingando da bola
                {
                    float u = t / 1.9f + k / (float)n; int cyc = (int)MathF.Floor(u); float p = u - cyc;
                    float rx = (Hash(k * 31 + cyc * 7) - 0.5f) * 0.5f;
                    float y0 = -MathF.Sqrt(0.2209f - rx * rx) + 0.03f;
                    float y = p < 0.25f ? y0 : y0 - Sq((p - 0.25f) / 0.75f) * 0.7f;
                    float sz = p < 0.25f ? 0.05f + 0.08f * (p / 0.25f) : 0.13f;
                    float a = Math.Min(1f, p / 0.1f) * (p > 0.7f ? 1f - (p - 0.7f) / 0.3f : 1f);
                    o.Add(new Spr(Venom, rx, y - sz * 0.3f, sz, sz * 1.25f, 0, e * a));
                }
                break;

            case GemArt.Caos:    // brasas roxas subindo
                for (int k = 0, n = 9 + 4 * more; k < n; k++)
                {
                    float u = t / 1.4f + k / (float)n;
                    int cyc = (int)MathF.Floor(u);
                    float p = u - cyc;
                    float x0 = (Hash(k * 41 + cyc * 9) - 0.5f) * 0.9f;
                    float y0 = 0.05f + Hash(k * 19 + cyc) * 0.3f;
                    float sz = 0.07f + 0.05f * Hash(k * 3 + cyc * 2);
                    float a = Math.Min(1f, p / 0.15f) * (1f - p);
                    o.Add(new Spr(Particle, x0 + 0.08f * MathF.Sin(t * 4f + k * 1.7f), y0 + p * 0.9f, sz, sz, 0, e * a));
                }
                {
                    var (_, bu, cyc) = Combust(t, e);
                    if (bu >= 0f)
                        for (int k = 0; k < 16; k++)
                        {
                            float ang = (k * 22.5f + Hash(cyc * 17 + k) * 20f) * MathF.PI / 180f;
                            float d = 0.30f + 0.95f * (1f - Sq(1f - bu));
                            float sz = (0.06f + 0.06f * Hash(k * 5 + cyc)) * (1f - 0.5f * bu);
                            o.Add(new Spr(Particle, MathF.Cos(ang) * d, 0.1f + MathF.Sin(ang) * d - 0.2f * bu * bu, sz, sz, 0, e * (1f - bu)));
                        }
                }
                break;
        }
    }

    internal static float Hash(int n)
    {
        unchecked
        {
            uint x = (uint)n * 747796405u + 2891336453u;
            x = ((x >> (int)((x >> 28) + 4u)) ^ x) * 277803737u;
            x = (x >> 22) ^ x;
            return (x & 0xFFFFFF) / 16777216f;
        }
    }
    static float Frac(float v) => v - MathF.Floor(v);
    static float Sq(float v) => v * v;
}

/// <summary>Gera as texturas de cada elemento. C# puro: roda fora do Unity (em segundo plano ou na prévia).</summary>
internal static class GemArt
{
    // Mesma ordem dos botões.
    public const int Gelo = 0, Caos = 1, Tempestade = 2, Corrompida = 3, Luz = 4, Sangue = 5;
    const int S = 128, P = 48;

    /// <summary>Explosão de V Blood: anel de choque, raios e núcleo na cor do elemento.</summary>
    static void VbTex(GemStyle g, int kind)
        {
            var ec = energyOf(kind);
            if (kind == Luz) ec = (1f, 0.96f, 0.86f);
            g.VbRing = g.Add(S, Paint(S, (x, y) =>
            {
                float r = Len(x, y);
                float core = Clamp01(1f - MathF.Abs(r - 0.84f) / 0.045f);
                float glow = Clamp01(1f - MathF.Abs(r - 0.80f) / 0.20f);
                float a = MathF.Max(core, glow * glow * 0.55f) * (0.75f + 0.25f * Fbm(x * 7f, y * 7f));
                float w = core * core;
                return (ec.r + (1f - ec.r) * w, ec.g + (1f - ec.g) * w, ec.b + (1f - ec.b) * w, a);
            }));
            g.VbRays = g.Add(S, Paint(S, (x, y) =>
            {
                float r = Len(x, y), an = MathF.Atan2(y, x);
                float a = 0f;
                for (int k = 0; k < 18; k++)
                {
                    float ca = k / 18f * MathF.Tau + (GemStyle.Hash(k * 7 + 1) - 0.5f) * 0.25f;
                    float d = MathF.Abs(MathF.IEEERemainder(an - ca, MathF.Tau));
                    float len = 0.45f + 0.55f * GemStyle.Hash(k * 13 + 5);
                    float wdt = 0.035f + 0.05f * GemStyle.Hash(k * 3 + 2);
                    float ray = Clamp01(1f - d / (wdt * (1.2f - r))) * Clamp01(1f - r / len);
                    a = MathF.Max(a, ray);
                }
                a = MathF.Max(a, Clamp01(1f - r / 0.25f) * 0.9f);
                float w = Clamp01(1f - r / 0.45f);
                return (ec.r + (1f - ec.r) * w, ec.g + (1f - ec.g) * w, ec.b + (1f - ec.b) * w, a);
            }));
            g.VbCore = g.Add(S, Paint(S, (x, y) =>
            {
                float r = Len(x, y);
                float f = Clamp01(1f - r);
                float w = Clamp01(1f - r / 0.35f);
                return (ec.r + (1f - ec.r) * w, ec.g + (1f - ec.g) * w, ec.b + (1f - ec.b) * w, f * f * f);
            }));
        }

    public static GemStyle Build(int kind)
    {
        var g = new GemStyle(kind);
        if (kind == Sangue || kind == Corrompida || kind == Gelo)
        {
            // Eclipse, planeta infestado e cristal: arte própria (Cosmic.cs), com cache em disco.
            VbTex(g, kind);
            g.Progress = g.Add(S, ProgressRing());
            GemStyle.BuildCosmic(g, kind, S);
            g.Scale = KindScale(kind);
            g.MeasureExtents();
            return g;
        }
        switch (kind)
        {
            case Luz:
                // Branco perolado com toque dourado; luz branca que se abre em arco-íris (prisma).
                Base(g, 0xB9B4C8, 0xFFFFFF, 0x8C7E5A, Sun, 0xD8B266, 0xFFFDF2, 0x8A6A2A, 0x3A3020, energy: 0xEEFFC0);
                g.Halo = g.Add(S, Halo(0xF6FFD8, 0x7FE0A0));   // paleta da luz do jogo: amarelo-pálido → verde-água
                g.A1 = g.Add(S, PrismBeams());
                g.A2 = g.Add(S, PrismRing());
                g.Particle = g.Add(64, GlintTex());
                g.M1 = g.Add(S, Rosette());
                g.M2 = g.Add(S, Aureola());
                g.M3 = g.Add(256, PrismScene());
                g.M4 = g.Add(256, Mandala());
                g.M5 = g.Add(64, LightOrb());
                g.M6 = g.Add(S, CometTail());
                g.M7 = g.Add(256, Corona());
                break;

            case Tempestade:
                // Raio dourado vivo sobre uma bola com bobina de cobre; bobinas de Tesla na Lendária.
                Base(g, 0x0B1A4E, 0x3456C0, 0x050C28, Bolt, 0x6AB8FF, 0xF0FAFF, 0x1A3A8A, 0x02081E, energy: 0x8AD8FF);   // estilhaços azul-elétricos
                g.Lightning = new int[8];   // relâmpago em alta qualidade (mesmo estilo dos arcos da esfera)
                for (int i = 0; i < 8; i++) g.Lightning[i] = g.Add(256, Gem3D.HqLightning(256, i * 13 + 5));
                g.VeinA = g.Add(S, HoleVeins(Bolt, false, 0x06143A, 0x2A5AB0));
                g.VeinB = g.Add(S, HoleVeins(Bolt, true, b0: 0x8AD8FF, b1: 0xFFFFFF));
                g.Halo = g.Add(S, Halo(0xA8DCFF, 0x2040C0));
                break;

            case Caos:
                // Caveira de obsidiana com chifres e mandíbula rugindo (inspirada no Talzur), bola de rocha vulcânica com lava roxa.
                // Bola de energia rúnica presa por correntes de magia, sobre a bola roxa de caos.
                Base(g, 0x2E0A58, 0x8A3AD8, 0x14022A, OrbShape, 0x7A2EC4, 0x9A38F0, 0x2E0A50, 0x0E0218, energy: 0xC060FF);
                g.Shine = Array.Empty<int>();
                g.Veins = g.Add(S, ChaosSparksTex());
                g.VeinA = g.Add(S, HoleVeins(OrbShape, false, 0x2A0838, 0x8A2AD0));
                g.VeinB = g.Add(S, HoleVeins(OrbShape, true, b0: 0xE070FF, b1: 0xFFD8FF));
                g.Shock = g.Add(S, ShockRingTex());
                g.Halo = g.Add(S, Halo(0xC27CFF, 0x4A1080));
                g.Particle = g.Add(P, Ember());
                break;
        }
        if (Mode3D && kind == Luz && LuzColor != "Diamante")
        {
            // A luz reluzida acompanha a cor da pedra: auras, raios, coroa e esferas tingidos.
            var tc = LuzGem().c;
            foreach (int id in new[] { g.Halo, g.A1, g.A2, g.Particle, g.M1, g.M2, g.M3, g.M4, g.M5, g.M6, g.M7, g.EnergyA, g.EnergyB })
            {
                if (id < 0) continue;
                var px = g.Tex[id];
                for (int q = 0; q < px.Length; q += 4)
                {
                    float lum = 0.3f * px[q] + 0.55f * px[q + 1] + 0.15f * px[q + 2];
                    px[q] = Clamp01(px[q] * 0.2f + lum * tc.X * 0.95f);
                    px[q + 1] = Clamp01(px[q + 1] * 0.2f + lum * tc.Y * 0.95f);
                    px[q + 2] = Clamp01(px[q + 2] * 0.2f + lum * tc.Z * 0.95f);
                }
            }
        }
        VbTex(g, kind);
        if (Mode3D)
        {
            var rimC = new System.Numerics.Vector3(energyOf(kind).r, energyOf(kind).g, energyOf(kind).b);   // (sem o anel de metal em volta das joias)
            if (kind == Luz)
            {
                // Buraco branco: centro ofuscante expelindo luz, disco em espiral para fora, erupções e faíscas.
                g.Tex[g.Ball] = Gem3D.WhiteHole(g.Size[g.Ball], 0.94f, 0f);
                g.OpaqueBall = true; g.EnergyOrb = true;
                g.BallFrames = new int[24];
                for (int i = 0; i < 24; i++) g.BallFrames[i] = g.Add(192, Gem3D.WhiteHole(192, 0.94f, i / 24f));
                var (lc, lfire) = LuzGem();   // diamante do halo da Lendária
                var dia = new Gem3D.GemMat { Base = lc, Deep = lc * 0.75f, Sparkle = 0.9f, Fire = lfire };
                g.GemFrames = new int[] { g.Ball };   // mantém o caminho 3D (sem brilhos 2D); não é desenhada
                g.RibbonTex = g.Add(64, Gem3D.ChaosRibbon(64, true)); g.LensTex = g.Add(256, Gem3D.LightRing(256));   // abate: supernova invertida
                // Feixe de luz (clarão ao ativar) e diamante pequeno do halo da Lendária.
                g.LuzBeam = g.Add(64, Paint(64, (x, y) => { float u = Clamp01((y + 1f) / 2f); float w = 0.05f + 0.25f * (1f - u); float a = MathF.Exp(-Sq(x / w)) * MathF.Sin(MathF.PI * u) * (1f - u * 0.6f); return (1f, 0.97f, 0.88f, Clamp01(a)); }));
                var hround = new System.Numerics.Vector2[12];
                for (int i = 0; i < 12; i++) { float a = i / 12f * MathF.Tau; hround[i] = new System.Numerics.Vector2(MathF.Cos(a), MathF.Sin(a)) * 0.8f; }
                g.HaloGem = g.Add(64, Gem3D.Render(Gem3D.Cut(hround, 0.5f, 0.28f, 0.7f, true), 0.3f, -0.5f, 64, dia, 1f));
            }
            if (kind == Tempestade)
            {
                // Bola de tempestade: nuvem carregada fervendo com clarões por dentro, e um núcleo que solta raios.
                g.Tex[g.Ball] = Gem3D.StormOrb(g.Size[g.Ball], 0.94f, 0f);
                g.OpaqueBall = true; g.EnergyOrb = true;
                g.BallFrames = new int[24];
                for (int i = 0; i < 24; i++) g.BallFrames[i] = g.Add(256, Gem3D.StormOrb(256, 0.94f, i / 24f));   // 256: a esfera aparece ampliada
                g.CoreFrames = new int[12];
                for (int i = 0; i < 12; i++) g.CoreFrames[i] = g.Add(256, Gem3D.StormCore(256, i));
                g.GemCoreFrames = new int[16];
                for (int i = 0; i < 16; i++) g.GemCoreFrames[i] = g.Add(192, Gem3D.StormGem(192, i, 16, 6));
                g.GemFrames = new[] { g.Ball };   // mantém o caminho 3D (sem brilhos 2D); não é desenhada
                // O globo de vidro não é desenhado, mas o índice guia a animação do abate e as descargas.
                g.GlobeShell = g.Add(8, new float[8 * 8 * 4]);
                g.VeinA = -1; g.VeinB = -1;
                // Lendária: estrelas binárias (duas estrelinhas de plasma orbitando). Tesla3D só marca que há Lendária 3D.
                g.Tesla3D = g.Add(8, new float[8 * 8 * 4]);
                g.SatFrames = new int[8];
                for (int i = 0; i < 8; i++) g.SatFrames[i] = g.Add(128, Gem3D.StormGem(128, i, 8, 3));
                g.ERing = g.Add(256, Gem3D.StormShock(256, 1));
                g.KillBeamTex = g.Add(256, Gem3D.KillBeam(256));
            }
            if (kind == Caos)
            {
                // Singularidade: núcleo negro com disco de energia roxa girando e fiapos caindo em espiral.
                g.Tex[g.Ball] = Gem3D.VoidOrb(g.Size[g.Ball], 0.94f, 0f);
                g.OpaqueBall = true; g.EnergyOrb = true;
                g.BallFrames = new int[24];
                for (int i = 0; i < 24; i++) g.BallFrames[i] = g.Add(192, Gem3D.VoidOrb(192, 0.94f, i / 24f));
                g.GemFrames = new[] { g.Ball };
                g.RibbonTex = g.Add(64, Gem3D.ChaosRibbon(64));
                g.LensTex = g.Add(256, Gem3D.ChaosLens(256));
                g.Veins = -1; g.VeinA = -1; g.VeinB = -1;
                g.ChainPulse = g.Add(32, Paint(32, (x, y) => { float r = Len(x, y); float c = MathF.Exp(-r * r / 0.05f), h = MathF.Exp(-r * r / 0.35f) * 0.6f; var col = Mix(Rgb(0x9A40FF), Rgb(0xF4E4FF), c); return (col.r, col.g, col.b, Clamp01(c + h)); }));
                g.HoleTex = g.Add(S, BlackHoleTex());
                g.DiskBack = new int[8];
                for (int i = 0; i < 8; i++) g.DiskBack[i] = g.Add(BatTex, AccretionDisk(i / 8f));
                g.StarCore = g.Add(S, Paint(S, (x, y) =>
                {
                    float r = Len(x, y);
                    float c = MathF.Exp(-r * r / 0.02f), h = MathF.Exp(-r * r / 0.16f) * 0.7f;
                    var col = Mix(Rgb(0x5A10A8), Rgb(0xC070FF), Clamp01(c * 1.2f));
                    return (col.r, col.g, col.b, Clamp01(c + h));
                }));
            }
            // Peças da animação de abate.
            if (kind == Caos)
            {
                g.KillRunes = new int[9];
                for (int i = 0; i < 9; i++) g.KillRunes[i] = g.Add(64, GlyphTex(SmallRune(i * 4 + 1 + i / 3), 64, 0.085f, true, 0.9f, 0xC050FF, 0xFFF0FF));
            }
            if (!g.OpaqueBall) Gem3D.SphereShade(g.Tex[g.Ball], g.Size[g.Ball], 0.94f, rimC);
        }
        if (kind == Luz)
            foreach (int ti in new[] { g.A1, g.A2, g.Halo })   // a aura ficava cortada num quadrado (borda da textura acesa)
                if (ti >= 0) EdgeFade(g.Tex[ti], g.Size[ti]);
        if (kind == Luz && LuzGreen < 0.999f) foreach (var t in g.Tex) Ungreen(t, LuzGreen);
        if (kind == Caos || kind == Tempestade)   // névoa fraca encostando na borda virava um quadrado na tela
        {
            foreach (int ti in g.BallFrames) EdgeFade(g.Tex[ti], g.Size[ti], 0.12f);
            if (g.Ball >= 0) EdgeFade(g.Tex[g.Ball], g.Size[g.Ball], 0.12f);
        }
        g.Scale = KindScale(kind);
        g.MeasureExtents();
        return g;
    }

    /// <summary>Tamanho de cada joia na barra, igualando o corpo visível ao do planeta da Corrompida.</summary>
    static float KindScale(int kind) => kind switch
    {
        Gelo => 1.25f,
        Caos => 1.35f,
        Tempestade => 1.25f,
        Luz => 1.30f,
        Sangue => 1.35f,
        _ => 1f,
    };

    /// <summary>Apaga suavemente o que encosta na borda da textura (círculo inscrito), para não aparecer um quadrado.</summary>
    static void EdgeFade(float[] px, int n, float width = 0.25f)
    {
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float r = MathF.Sqrt(u * u + v * v);
                px[(y * n + x) * 4 + 3] *= Clamp01((1f - r) / width);
            }
    }

    /// <summary>Quanto do verde da paleta da luz fica (1 = todo, 0 = só amarelo e branco).</summary>
    internal static float LuzGreen = 0.2f;   // escolhido: verde 20%, amarelo realçado

    /// <summary>Tira parte do verde: o excesso de verde vira amarelo (sobe o vermelho) e um pouco de branco.</summary>
    static void Ungreen(float[] px, float keep)
    {
        float k = 1f - keep;
        for (int o = 0; o + 3 < px.Length; o += 4)
        {
            float r = px[o], gr = px[o + 1], b = px[o + 2];
            float ex = gr - r;
            if (ex <= 0f) continue;   // sem verde sobrando: branco, prata e dourado ficam como estão
            r += ex * k;
            b += (gr - b) * k * 0.35f;                     // puxa para o branco também
            b *= 1f - 0.22f * k;                           // e um pouco mais de amarelo (menos azul)
            float lift = 1f + 0.12f * k;                   // realce leve do amarelo/branco
            px[o] = Math.Min(1f, r * lift); px[o + 1] = Math.Min(1f, gr * lift); px[o + 2] = Math.Min(1f, b * lift);
        }
    }

    /// <summary>Estilo 3D: as mesmas artes, com relevo, luz e materiais.</summary>
    internal const bool Mode3D = true;   // o estilo clássico 2D foi removido: as joias são sempre 3D
    /// <summary>Cor do sol da Luz no estilo 3D (config [Visual] CorLuz).</summary>
    internal static string LuzColor = "Diamante";
    static (System.Numerics.Vector3 c, bool fire) LuzGem() => LuzColor switch
    {
        "TopazioDourado" => (new System.Numerics.Vector3(1.0f, 0.72f, 0.22f), false),
        "Citrino" => (new System.Numerics.Vector3(1.0f, 0.85f, 0.35f), false),
        "Champanhe" => (new System.Numerics.Vector3(0.95f, 0.82f, 0.62f), true),
        "SafiraClara" => (new System.Numerics.Vector3(0.60f, 0.78f, 1.0f), true),
        _ => (new System.Numerics.Vector3(0.92f, 0.93f, 0.98f), true),
    };

    static (float r, float g, float b) energyOf(int e) => e switch
    {
        Gelo => Rgb(0x8AD8FF), Caos => Rgb(0xC060FF), Tempestade => Rgb(0x8AD8FF),
        Corrompida => Rgb(0x9CF050), Luz => Rgb(0xD8FF9A), _ => Rgb(0xFF3A50),
    };

    delegate float Sd(float x, float y);
    delegate (float r, float g, float b)? GemColorFn(float x, float y, float d);

    static void Base(GemStyle g, int ballDark, int ballLight, int ballRim, Sd shape,
                     int gemDark, int gemLight, int gemEdge, int hole, GemColorFn? custom = null, int energy = -1, float gemWhite = 1f)
    {
        int en = energy >= 0 ? energy : gemLight;
        g.Ball = g.Add(S, BallTex(ballDark, ballLight, ballRim));
        g.Hole = g.Add(S, HoleTex(shape, hole, ballLight));
        g.Shadow = g.Add(S, ShadowTex(shape));
        Sd? fs = shape == (Sd)Skull ? SkullSilhouette : null;
        g.Gem = g.Add(S, CrystalTex(shape, gemDark, gemLight, gemEdge, custom, facetShape: fs, white: gemWhite));
        g.Gem2 = g.Add(S, CrystalTex(shape, gemDark, gemLight, gemEdge, custom, facets: 12f, polished: true, facetShape: fs, white: gemWhite));
        g.RingBronze = g.Add(S, Ring(0));
        g.RingSilver = g.Add(S, Ring(1));
        g.RingGold = g.Add(S, Ring(2));
        g.GemGlow = g.Add(S, GlowTex(shape, gemLight));
        g.Shard = g.Add(P, CrystalSmall(P, ShardShape, gemDark, gemLight, gemEdge));
        g.Progress = g.Add(S, ProgressRing());
        g.Cracks = g.Add(S, CracksTex(shape, en, g.Kind * 97 + 13));
        // Brilho em loop e cintilação nas pontas, para todas as joias.
        g.Shine = new int[8];
        for (int i = 0; i < 8; i++) g.Shine[i] = g.Add(S, ShineTex(shape, -1.1f + 2.2f * i / 7f));
        g.Glint = g.Add(64, GlintTex());
        FindTips(shape, out g.TipX, out g.TipY);
        g.EnergyA = g.Add(S, EnergyTex(shape, en, 3.7f + g.Kind));
        g.EnergyB = g.Add(S, EnergyTex(shape, en, 11.3f + g.Kind));
    }

    // ───────────────────────── formas (distância com sinal) ─────────────────────────

    static float Sun(float x, float y)
    {
        float d = Len(x, y) - 0.30f;
        float ang = MathF.Atan2(y, x);
        float step = MathF.Tau / 8f;
        float ra = MathF.PI / 2f + MathF.Round((ang - MathF.PI / 2f) / step) * step;
        Rot(x, y, MathF.PI / 2f - ra, out float px, out float py);
        return MathF.Min(d, Poly(px, py, -0.17f, 0.40f, 0.17f, 0.40f, 0f, 0.80f));
    }

    static float Flake(float x, float y)
    {
        // Floco natural: hexágono fino ligando os braços pelo meio, e as pontas
        // cristalizadas saindo para fora dele.
        float d = Len(x, y) - 0.12f;
        const float hexR = 0.46f, tip = 0.86f;
        for (int k = 0; k < 6; k++)
        {
            float a = MathF.PI / 2f + k * MathF.PI / 3f;
            float dx = MathF.Cos(a), dy = MathF.Sin(a);
            // Braço principal, afinando até a ponta.
            float pax = x, pay = y, bax = dx * tip, bay = dy * tip;
            float h = Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            d = MathF.Min(d, Len(pax - bax * h, pay - bay * h) - (0.05f - 0.025f * h));
            // Ponta cristalizada: losango no fim do braço.
            Rot(x - dx * 0.80f, y - dy * 0.80f, MathF.PI / 2f - a, out float qx, out float qy);
            d = MathF.Min(d, PolyN(qx, qy, new[] { 0f, 0.12f, 0.055f, 0f, 0f, -0.08f, -0.055f, 0f }));
            // Galhos: um par dentro do hexágono, um par maior fora dele.
            foreach (var (dist, len, w) in new[] { (0.28f, 0.12f, 0.030f), (0.62f, 0.17f, 0.034f) })
            {
                float bx = dx * dist, by = dy * dist;
                for (int sgn = -1; sgn <= 1; sgn += 2)
                {
                    float ba = a + sgn * MathF.PI / 3.6f;
                    d = MathF.Min(d, Seg(x, y, bx, by, bx + MathF.Cos(ba) * len, by + MathF.Sin(ba) * len) - w);
                }
            }
            // Hexágono fino ligando este braço ao próximo.
            float a2 = a + MathF.PI / 3f;
            d = MathF.Min(d, Seg(x, y, dx * hexR, dy * hexR, MathF.Cos(a2) * hexR, MathF.Sin(a2) * hexR) - 0.028f);
        }
        return d;
    }

    // ───────── Tempestade: raio vivo, bobinas ─────────

    // Antena de bobina: haste de metal com esfera no topo e anéis em volta, menores para cima.
    static readonly float[] CoilY = { -0.58f, -0.08f, 0.34f }, CoilR = { 0.88f, 0.64f, 0.42f };
    const float CoilK = 0.36f, CoilTube = 0.06f, CoilH = 0.09f;

    // ───────── Caos: bola de energia rúnica ─────────

    static float OrbShape(float x, float y) => Len(x, y) - 0.62f;

    // ───────── Caos: gárgula demoníaca (criatura original) ─────────

    /// <summary>Faíscas violeta estalando na superfície da bola.</summary>
    static float[] ChaosSparksTex() => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        if (r > 0.92f) return default;
        float n = Fbm(x * 3.0f + 5f, y * 3.0f - 2f);
        float v = Clamp01(1f - MathF.Abs(n - 0.5f) / 0.018f) * Clamp01((r - 0.30f) / 0.3f);
        float glow = Clamp01(1f - MathF.Abs(n - 0.5f) / 0.07f) * 0.3f * Clamp01((r - 0.30f) / 0.3f);
        float a = Math.Max(v, glow);
        if (a <= 0f) return default;
        var c = Mix(Rgb(0xB050FF), Rgb(0xFFF0FF), v);
        return (c.r, c.g, c.b, a * Clamp01((0.92f - r) / 0.03f));
    });

    /// <summary>Onda de choque roxa (anel grosso que se desfaz).</summary>
    static float[] ShockRingTex() => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float a = Clamp01(1f - MathF.Abs(r - 0.86f) / 0.10f);
        a *= 0.6f + 0.4f * Fbm(x * 6f, y * 6f);
        var c = Mix(Rgb(0x8A30E0), Rgb(0xF0C8FF), Clamp01(1f - MathF.Abs(r - 0.88f) / 0.03f));
        return (c.r, c.g, c.b, a);
    });

    internal const int BatTex = 256;




    /// <summary>Buraco negro: disco escuro com anel de fótons fino e aceso em volta.</summary>
    static float[] BlackHoleTex() => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float ring = MathF.Exp(-Sq((r - 0.56f) / 0.025f)) + MathF.Exp(-Sq((r - 0.60f) / 0.07f)) * 0.45f;
        float dark = Clamp01((0.555f - r) / 0.02f);
        float a = Clamp01(dark + ring);
        if (a <= 0.003f) return default;
        var col = Mix(Rgb(0x020004), Rgb(0xE8B0FF), Clamp01(ring * (1f - dark)));
        return (col.r, col.g, col.b, a);
    });

    /// <summary>Disco de acreção visto inclinado (achatado), girando: listras de plasma rosa-roxo, mais quente por dentro.</summary>
    static float[] AccretionDisk(float phase) => Paint(BatTex, (x, y) =>
    {
        float yy = y / 0.38f;                    // inclinado: achatado na vertical
        float r = Len(x, yy);
        if (r < 0.56f || r > 0.98f) return default;
        float ang = MathF.Atan2(yy, x);
        float sw = Fbm(ang * 2.2f / MathF.PI + phase * 2f + r * 3f, r * 8f - phase * 6f);
        float band = 0.5f + 0.5f * MathF.Sin(ang * 3f + r * 18f - phase * MathF.Tau * 3f);
        float hot = Clamp01(1f - (r - 0.56f) / 0.42f);
        float doppler = 0.65f + 0.35f * MathF.Cos(ang);                     // um lado mais claro (vindo em nossa direção)
        float a = Clamp01((0.35f + 0.9f * sw) * (0.55f + 0.5f * band) * (0.5f + 1.1f * hot) * doppler) * Clamp01((r - 0.56f) / 0.03f) * Clamp01((0.98f - r) / 0.10f);
        var col = Mix(Rgb(0x5A10A8), Rgb(0xFF90E8), Clamp01(hot * 0.8f + sw * 0.3f));
        col = Mix(col, Rgb(0xFFF0FF), Clamp01(hot * hot * band - 0.4f));
        return (col.r, col.g, col.b, a);
    });



    /// <summary>Orbe de vidro (só a casca): borda refratando mais grossa, reflexo de janela, brilho e cáustica embaixo.</summary>
    static float Sm(float a, float b, float v) { float q = Clamp01((v - a) / (b - a)); return q * q * (3f - 2f * q); }

    /// <summary>Pontas para onde a energia tenta escapar (coordenadas do morcego aberto): asas em cima, meio e embaixo.</summary>
    [ThreadStatic] static float[] EnTargets;   // pontos sorteados dentro do gelo (coordenadas do morcego aberto)

    static float SegDist(float px, float py, float ax, float ay, float bx, float by, out float tt)
    {
        float vx = bx - ax, vy = by - ay, l2 = vx * vx + vy * vy;
        tt = l2 > 0f ? Math.Clamp(((px - ax) * vx + (py - ay) * vy) / l2, 0f, 1f) : 0f;
        return Len(px - ax - vx * tt, py - ay - vy * tt);
    }

    /// <summary>
    /// Energia leitosa (opaca) dentro do gelo. ev = -1: só o núcleo rondando no peito; senão uma língua de energia
    /// saindo do peito em direção à ponta ev, até "reach" (0..1) do caminho, com a cabeça inchada.
    /// </summary>
    static float[] EnergyTex(float[] lm, int ev, float reach) => Paint(S, (x, y) =>
    {
        int i = Math.Clamp((int)((x + 1f) * 0.5f * S), 0, S - 1), j = Math.Clamp((int)((y + 1f) * 0.5f * S), 0, S - 1);
        int o = (j * S + i) * 3;
        float cov = lm[o + 2];
        if (cov <= 0f) return default;
        float lx = lm[o], ly = lm[o + 1];
        float cx0 = 0f, cy0 = 0.02f;
        float f;
        if (ev < 0) f = MathF.Exp(-(Sq(lx - cx0) + Sq(ly - cy0) * 0.6f) / 0.04f) * 0.85f;
        else
        {
            float tx = EnTargets[ev * 2], ty = EnTargets[ev * 2 + 1];
            float hx = cx0 + (tx - cx0) * reach, hy = cy0 + (ty - cy0) * reach;
            float d = SegDist(lx, ly, cx0, cy0, hx, hy, out float tt);
            float wdt = 0.07f + 0.08f * tt;                                   // engrossa na frente
            float body = MathF.Exp(-Sq(d / wdt));
            float head = MathF.Exp(-(Sq(lx - hx) + Sq(ly - hy)) / Sq(0.13f + 0.05f * reach));
            f = MathF.Max(body * 0.8f, head);
        }
        if (f < 0.01f) return default;
        float n = Fbm(lx * 6f + ev * 3.1f, ly * 6f - ev * 1.7f);
        f *= 0.75f + 0.5f * n;
        var c = Mix(Rgb(0x0C48C8), Rgb(0x30B8FF), Clamp01(f));
        c = Mix(c, Rgb(0xE8FAFF), Clamp01(f * f * 1.4f - 0.55f));
        return (c.r, c.g, c.b, Clamp01(f * 1.3f) * cov);
    });


    /// <summary>Ruído suave no tempo (0..1), para coisas que oscilam sem ritmo certo.</summary>
    internal static float SmoothNoise(float x, int seed)
    {
        int i = (int)MathF.Floor(x); float f = x - i; f = f * f * (3f - 2f * f);
        return GemStyle.Hash(i * 7 + seed * 131) * (1f - f) + GemStyle.Hash((i + 1) * 7 + seed * 131) * f;
    }

    internal const float BallR = 0.94f;

    static List<(float, float, float, float)> Arc(List<(float, float, float, float)> l, float cx, float cy, float r, float a0, float a1, int n = 10)
    {
        for (int i = 0; i < n; i++)
        {
            float u0 = (a0 + (a1 - a0) * i / n) * MathF.PI / 180f, u1 = (a0 + (a1 - a0) * (i + 1) / n) * MathF.PI / 180f;
            l.Add((cx + MathF.Cos(u0) * r, cy + MathF.Sin(u0) * r, cx + MathF.Cos(u1) * r, cy + MathF.Sin(u1) * r));
        }
        return l;
    }

    /// <summary>Runas menores do círculo: combinações de traços do mesmo alfabeto vampírico.</summary>
    static List<(float, float, float, float)> SmallRune(int i)
    {
        var l = new List<(float, float, float, float)> { (0f, -0.6f, 0f, 0.6f) };
        switch (i % 3)   // topo
        {
            case 0: Arc(l, 0f, 0.62f, 0.26f, 200f, 340f, 8); break;
            case 1: l.Add((-0.28f, 0.70f, 0f, 0.42f)); l.Add((0f, 0.42f, 0.28f, 0.70f)); break;
            case 2: l.Add((0f, 0.78f, -0.14f, 0.62f)); l.Add((-0.14f, 0.62f, 0f, 0.46f)); l.Add((0f, 0.46f, 0.14f, 0.62f)); l.Add((0.14f, 0.62f, 0f, 0.78f)); break;
        }
        switch ((i / 3) % 2)   // meio
        {
            case 0: l.Add((0f, 0.05f, -0.40f, 0.25f)); l.Add((-0.40f, 0.25f, -0.36f, -0.05f)); l.Add((0f, 0.05f, 0.40f, 0.25f)); l.Add((0.40f, 0.25f, 0.36f, -0.05f)); break;
            case 1: l.Add((-0.32f, 0.08f, 0.32f, 0.08f)); break;
        }
        switch ((i / 6) % 2 + (i % 2) * 2)   // base
        {
            case 0: l.Add((-0.22f, -0.40f, -0.14f, -0.72f)); l.Add((0.22f, -0.40f, 0.14f, -0.72f)); l.Add((-0.26f, -0.40f, 0.26f, -0.40f)); break;
            case 1: l.Add((0f, -0.30f, -0.28f, -0.62f)); l.Add((0f, -0.30f, 0.28f, -0.62f)); break;
            case 2: Arc(l, 0f, -0.42f, 0.22f, 20f, 160f, 8); break;
            default: l.Add((-0.24f, -0.25f, 0.24f, -0.25f)); l.Add((-0.16f, -0.50f, 0.16f, -0.50f)); break;
        }
        return l;
    }

    static float SegDist(List<(float ax, float ay, float bx, float by)> segs, float x, float y)
    {
        float d = 9f;
        foreach (var q in segs) d = MathF.Min(d, Seg(x, y, q.ax, q.ay, q.bx, q.by));
        return d;
    }

    /// <summary>Traço da runa aceso: núcleo branco-ciano com brilho em volta.</summary>
    static float[] GlyphTex(List<(float, float, float, float)> segs, int size, float width, bool glow, float haloK = 0.75f, int col0 = 0x22C8FF, int col1 = 0xE8FCFF) => Paint(size, (x, y) =>
    {
        float d = SegDist(segs, x, y) - width;
        float core = Cover(d, size);
        float halo = MathF.Exp(-Math.Max(d, 0f) / (width * 3.5f)) * haloK;
        var c = Mix(Rgb(col0), Rgb(col1), core * 0.7f);
        return (c.r, c.g, c.b, Clamp01(Math.Max(core, glow ? halo : 0f)));
    });

    static float IceShard(float x, float y) => PolyN(x, y, new[] { 0f, 0.95f, 0.26f, 0.5f, 0.22f, -0.6f, 0f, -0.95f, -0.26f, -0.5f, -0.22f, 0.6f });

    /// <summary>Faixa de luz diagonal recortada no formato da joia (um quadro do brilho em loop).</summary>
    static float[] ShineTex(Sd shape, float pos) => Paint(S, (x, y) =>
    {
        float d = shape(x, y);
        float a = Cover(d + 0.01f, S);
        if (a <= 0f) return default;
        float u = (x + y) * 0.7071f - pos;
        float band = MathF.Exp(-u * u / 0.018f) + 0.5f * MathF.Exp(-(u + 0.20f) * (u + 0.20f) / 0.003f);
        return (0.92f, 0.98f, 1f, a * Clamp01(band));
    });

    /// <summary>Cintilação de 4 pontas.</summary>
    static float[] GlintTex() => Paint(64, (x, y) =>
    {
        float c1 = Clamp01(1f - MathF.Abs(x) / 0.05f) * Clamp01(1f - MathF.Abs(y));
        float c2 = Clamp01(1f - MathF.Abs(y) / 0.05f) * Clamp01(1f - MathF.Abs(x));
        float core = Clamp01(1f - Len(x, y) / 0.25f);
        float a = Clamp01(MathF.Max(c1, c2) + core * core);
        return (0.92f, 0.98f, 1f, a);
    });

    static (float, float, float)? EyeColor(float x, float y, float d)
    {
        float r = Len(x, y);
        // Pupila em fenda vertical.
        float slit = MathF.Max(Len(x + 0.28f, y) - 0.33f, Len(x - 0.28f, y) - 0.33f);
        if (slit < 0f) return (0.02f, 0.0f, 0.03f);
        if (r < 0.29f)
        {
            // Íris verde ácida, brilhando mais no centro.
            float k = Clamp01(1f - r / 0.29f);
            var c = Mix(Rgb(0x2E9A1A), Rgb(0xB8FF6A), k * k);
            float ring = Clamp01(1f - MathF.Abs(r - 0.27f) / 0.025f);
            return Mix(c, Rgb(0x0E3A06), ring * 0.8f);
        }
        return null; // resto: esclera roxa escura, sombreada como joia
    }

    static float Bolt(float x, float y)
    {
        // Raio em zigue-zague.
        return PolyN(x, y, new[]
        {
            0.08f, 0.86f, 0.46f, 0.86f, 0.14f, 0.16f, 0.42f, 0.16f,
            -0.28f, -0.86f, -0.04f, -0.08f, -0.32f, -0.08f,
        });
    }

    static float SkullSilhouette(float x, float y)
        => SMin(Len(x / 1.06f, y - 0.12f) - 0.56f, Box(x, y + 0.36f, 0.29f, 0.17f) - 0.07f, 0.12f);

    static float Skull(float x, float y)
    {
        // Crânio largo + mandíbula mais estreita, unidos suavemente.
        float head = Len(x / 1.06f, y - 0.12f) - 0.56f;
        float jaw = Box(x, y + 0.36f, 0.29f, 0.17f) - 0.07f;
        float d = SMin(head, jaw, 0.12f);
        // Só dois cortes curtos entre os dentes, saindo da base da mandíbula.
        float teeth = Box(MathF.Abs(x) - 0.10f, y + 0.56f, 0.024f, 0.075f);
        return MathF.Max(d, -teeth);
    }

    // Olhos grandes e angulosos, mais baixos perto do nariz (cara de brava).
    static float SkullEye(float x, float y)
        => PolyN(MathF.Abs(x), y, new[] { 0.10f, 0.02f, 0.40f, 0.08f, 0.41f, 0.24f, 0.28f, 0.31f, 0.12f, 0.21f }) - 0.045f;

    static float SkullNose(float x, float y)
        => Poly(x, y, -0.075f, -0.07f, 0.075f, -0.07f, 0f, -0.21f) - 0.015f;

    // Olhos e nariz escuros dentro do cristal, com um brilho roxo no fundo.
    static (float, float, float)? SkullColor(float x, float y, float d)
    {
        float e = MathF.Min(SkullEye(x, y), SkullNose(x, y));
        if (e > 0.012f) return null;
        float inner = Clamp01(-e / 0.08f);
        var c = Mix(Rgb(0x0C0216), Rgb(0x6A1FB0), inner * 0.55f);
        float lip = Clamp01(1f - MathF.Abs(e) / 0.012f);
        return Mix(c, Rgb(0x1A0430), lip);
    }

    // ───────────────────────── camadas básicas ─────────────────────────

    static float[] BallTex(int dark, int light, int rim) => Paint(S, (x, y) =>
    {
        float d = Len(x, y) - 0.94f;
        float a = Cover(d, S);
        if (a <= 0f) return default;
        float nz = MathF.Sqrt(MathF.Max(0f, 1f - (x * x + y * y) / (0.94f * 0.94f)));
        float l = Clamp01(0.55f + 0.45f * (-0.45f * x + 0.55f * y + 0.70f * nz));
        var c = Mix(Rgb(dark), Rgb(light), l);
        float spec = MathF.Pow(Clamp01(1f - Len(x + 0.38f, y - 0.42f) / 0.38f), 2f) * 0.5f;
        c = Mix(c, (1f, 1f, 0.95f), spec);
        float rimK = Clamp01(1f - MathF.Abs(d + 0.025f) / 0.03f);
        c = Mix(c, Rgb(rim), rimK * 0.8f);
        return (c.r, c.g, c.b, a);
    });

    /// <summary>
    /// Joia de cristal lapidado: borda chanfrada dividida em facetas planas (cada uma
    /// iluminada de um jeito), mesa plana no meio, linhas de corte claras, brilho
    /// especular forte e um pouco de transparência.
    /// </summary>
    /// <summary>
    /// Joia de cristal lapidada em facetas: cada parte da forma se divide pela linha do meio
    /// (onde as bordas se encontram) em faces planas claras e escuras, com arestas brilhantes,
    /// contorno escuro e reflexo em estrela. Mesmo princípio da estrela de gelo.
    /// </summary>
    static float[] CrystalTex(Sd shape, int dark, int light, int edge, GemColorFn? custom, float facets = 8f, bool polished = false, Sd? facetShape = null, float white = 1f) => Paint(S, (x, y) =>
    {
        float d = shape(x, y);
        float a = Cover(d, S);
        if (a <= 0f) return default;

        var fs = facetShape ?? shape;   // forma usada para as facetas (pode ser a silhueta lisa)
        int Sector(float px, float py)
        {
            const float h = 0.008f;
            float gx = fs(px + h, py) - fs(px - h, py);
            float gy = fs(px, py + h) - fs(px, py - h);
            float ang = MathF.Atan2(gy, gx);
            return (int)MathF.Round(ang / (MathF.Tau / facets));
        }

        // Normal da face = direção (arredondada) até a borda mais próxima, inclinada para fora.
        int sec = Sector(x, y);
        float q = sec * (MathF.Tau / facets);
        const float slope = 0.75f;
        float nx = MathF.Cos(q) * MathF.Sin(slope), ny = MathF.Sin(q) * MathF.Sin(slope), nz = MathF.Cos(slope);
        const float lx = -0.48f, ly = 0.58f, lz = 0.66f;
        float lit = Clamp01(nx * lx + ny * ly + nz * lz);
        float hz = lz + 1f, hl = Len3(lx, ly, hz);
        float spec = MathF.Pow(Clamp01((nx * lx + ny * ly + nz * hz) / hl), 30f);

        var dk = Rgb(dark); var lt = Rgb(light);
        var mid = Mix(dk, lt, 0.5f);
        float k = Clamp01((lit - 0.25f) / 0.6f);
        var c = k < 0.5f ? Mix(Mix(dk, (0f, 0f, 0f), 0.25f), mid, k * 2f) : Mix(mid, lt, (k - 0.5f) * 2f);

        var cc = custom?.Invoke(x, y, d);
        if (cc.HasValue) c = Mix(cc.Value, c, 0.15f);   // detalhes próprios (íris, olhos da caveira) quase intactos

        // Arestas: onde a faceta muda (linha do meio de cada parte e divisas entre facetas).
        const float e = 0.012f;
        bool seam = Sector(x + e, y) != sec || Sector(x - e, y) != sec || Sector(x, y + e) != sec || Sector(x, y - e) != sec;
        if (seam && !cc.HasValue && d < -0.02f) c = Mix(c, Mix(lt, (1f, 1f, 1f), 0.55f * white), 0.65f);

        // Contorno, reflexo e brilho em estrela.
        float rim = Clamp01(1f - MathF.Abs(d + 0.012f) / 0.016f);
        c = Mix(c, Rgb(edge), rim * 0.9f);
        c = Mix(c, (1f, 1f, 1f), Clamp01(spec * 0.8f * white));
        float sx = x + 0.18f, sy = y - 0.28f;
        float star = Clamp01(1f - Len(sx, sy) / 0.05f) + Clamp01(1f - MathF.Abs(sx) / 0.011f) * Clamp01(1f - MathF.Abs(sy) / 0.14f)
                   + Clamp01(1f - MathF.Abs(sy) / 0.011f) * Clamp01(1f - MathF.Abs(sx) / 0.14f);
        star *= shape(x, y) < -0.01f ? 1f : 0f;
        c = Mix(c, (1f, 1f, 1f), Clamp01(star) * (polished ? 0.9f : 0.65f) * Math.Max(white, 0.5f));
        if (polished)
        {
            c = Mix(c, Mix(lt, (1f, 1f, 1f), 0.35f), Clamp01(k - 0.6f) * 0.6f);  // faces claras mais vivas
            float s2x = x - 0.22f, s2y = y + 0.16f;
            float star2 = Clamp01(1f - Len(s2x, s2y) / 0.035f) + Clamp01(1f - MathF.Abs(s2x) / 0.009f) * Clamp01(1f - MathF.Abs(s2y) / 0.09f)
                        + Clamp01(1f - MathF.Abs(s2y) / 0.009f) * Clamp01(1f - MathF.Abs(s2x) / 0.09f);
            star2 *= shape(x, y) < -0.01f ? 1f : 0f;
            c = Mix(c, (1f, 1f, 1f), Clamp01(star2) * 0.7f);
        }
        return (Clamp01(c.Item1), Clamp01(c.Item2), Clamp01(c.Item3), a * 0.97f);
    });

    /// <summary>Acha as pontas da forma (máximos locais do raio da borda) para a cintilação.</summary>
    static void FindTips(Sd shape, out float[] tx, out float[] ty)
    {
        const int n = 72;
        var r = new float[n];
        for (int i = 0; i < n; i++)
        {
            float a = i * MathF.Tau / n, dx = MathF.Cos(a), dy = MathF.Sin(a);
            float rr = 0.02f;
            while (rr < 0.98f && shape(dx * rr, dy * rr) < 0f) rr += 0.01f;
            r[i] = rr;
        }
        var xs = new List<float>(); var ys = new List<float>();
        for (int i = 0; i < n; i++)
        {
            bool max = r[i] > 0.4f;
            for (int k = 1; k <= 3 && max; k++)
                if (r[(i + k) % n] > r[i] || r[(i - k + n) % n] >= r[i]) max = false;
            if (!max) continue;
            float a = i * MathF.Tau / n;
            xs.Add(MathF.Cos(a) * (r[i] - 0.06f)); ys.Add(MathF.Sin(a) * (r[i] - 0.06f));
        }
        if (xs.Count == 0)   // forma arredondada: usa alguns pontos da borda
            for (int i = 0; i < 4; i++)
            {
                int idx = (i * n / 4 + n / 8) % n;
                float a = idx * MathF.Tau / n;
                xs.Add(MathF.Cos(a) * r[idx] * 0.85f); ys.Add(MathF.Sin(a) * r[idx] * 0.85f);
            }
        tx = xs.ToArray(); ty = ys.ToArray();
    }

    static float[] CrystalSmall(int size, Sd shape, int dark, int light, int edge) => Paint(size, (x, y) =>
    {
        float d = shape(x, y);
        float a = Cover(d, size);
        if (a <= 0f) return default;
        // Duas metades (esquerda clara, direita escura) = cristal facetado em miniatura.
        var c = x < 0f ? Mix(Rgb(light), (1f, 1f, 1f), 0.3f) : Rgb(dark);
        c = Mix(c, Rgb(light), Clamp01(0.4f + y * 0.4f) * 0.4f);
        float rim = Clamp01(1f - MathF.Abs(d + 0.03f) / 0.04f);
        c = Mix(c, Rgb(edge), rim * 0.6f);
        return (c.r, c.g, c.b, a * 0.95f);
    });

    static float ShardShape(float x, float y) => PolyN(x, y, new[] { 0f, 0.95f, 0.42f, 0.1f, 0f, -0.95f, -0.42f, 0.1f });

    /// <summary>Aro em volta da bola: prata lisa ou ouro com pequenas gemas.</summary>
    /// <param name="metal">0 bronze, 1 prata, 2 ouro (com gemas).</param>
    static float[] Ring(int metal) => Paint(S, (x, y) =>
    {
        bool gold = metal == 2;
        float r = Len(x, y);
        float inner = gold ? 0.86f : 0.89f, outer = 0.99f;
        float d = MathF.Max(inner - r, r - outer);
        float a = Cover(d, S);
        float ang = MathF.Atan2(y, x);
        // Metal: claro em cima à esquerda, escuro embaixo à direita, com faixa brilhante no meio.
        float l = Clamp01(0.5f + 0.5f * (-0.6f * x + 0.8f * y) / Math.Max(r, 0.01f));
        float mid = 1f - MathF.Abs((r - (inner + outer) / 2f) / ((outer - inner) / 2f));
        var dark = metal == 2 ? Rgb(0x7A4E0A) : metal == 1 ? Rgb(0x5E6670) : Rgb(0x4A2810);
        var light = metal == 2 ? Rgb(0xFFE38A) : metal == 1 ? Rgb(0xF2F6FA) : Rgb(0xE0A06A);
        var c = Mix(dark, light, Clamp01(l * 0.7f + mid * 0.4f));
        float alpha = a;
        if (gold)
        {
            // 8 pequenas gemas vermelhas encravadas no aro.
            float step = MathF.Tau / 8f;
            float qa = MathF.Round(ang / step) * step;
            float gd = Len(x - MathF.Cos(qa) * 0.925f, y - MathF.Sin(qa) * 0.925f) - 0.045f;
            float ga = Cover(gd, S);
            if (ga > 0f)
            {
                var gc = Mix(Rgb(0x8A0018), Rgb(0xFF6A7A), Clamp01(0.5f - gd * 8f + (y - MathF.Sin(qa) * 0.925f) * 6f));
                c = Mix(c, gc, ga);
                alpha = Math.Max(alpha, ga);
            }
        }
        if (alpha <= 0f) return default;
        return (c.r, c.g, c.b, alpha);
    });

    /// <summary>Brilho suave no formato da joia (luz interna).</summary>
    static float[] GlowTex(Sd shape, int color) => Paint(S, (x, y) =>
    {
        float d = shape(x / 0.9f, y / 0.9f) * 0.9f;
        float a = Clamp01(1f - (d + 0.05f) / 0.18f);
        var c = Mix(Rgb(color), (1f, 1f, 1f), 0.5f);
        return (c.r, c.g, c.b, a * a * 0.8f);
    });

    /// <summary>Anel fino do progresso até o próximo nível (preenchido pelo Unity).</summary>
    static float[] ProgressRing() => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float d = MathF.Abs(r - 0.955f) - 0.03f;
        return (1f, 1f, 1f, Cover(d, S));
    });

    // ───────── motivos do nível Lendário ─────────

    /// <summary>Veias no fundo do buraco: rede orgânica (bright = camada que pulsa).</summary>
    static float[] HoleVeins(Sd shape, bool bright, int d0 = 0x3A0008, int d1 = 0x9A0A22, int b0 = 0xFF2A44, int b1 = 0xFFB0B8) => Paint(S, (x, y) =>
    {
        float inside = shape(x, y) - 0.02f;
        if (inside > 0f) return default;
        float n1 = Fbm(x * 3.1f + 4.2f, y * 3.1f - 1.3f), n2 = Fbm(x * 5.3f - 2.1f, y * 5.3f + 7.7f);
        float v = MathF.Max(Clamp01(1f - MathF.Abs(n1 - 0.5f) / 0.035f), 0.7f * Clamp01(1f - MathF.Abs(n2 - 0.5f) / 0.028f));
        float fade = Clamp01(-inside / 0.06f);
        if (v <= 0f) return default;
        var c = bright ? Mix(Rgb(b0), Rgb(b1), v * 0.5f) : Mix(Rgb(d0), Rgb(d1), v);
        return (c.r, c.g, c.b, v * fade * (bright ? 0.9f : 0.8f));
    });

    /// <summary>Sangue: morcego.</summary>
    static float[] Bat() => Paint(64, (x, y) =>
    {
        float ax = MathF.Abs(x);
        float wing = PolyN(ax, y, new[] { 0.06f, 0.12f, 0.34f, 0.40f, 0.62f, 0.34f, 0.97f, 0.08f, 0.80f, -0.04f,
                                          0.70f, 0.02f, 0.58f, -0.14f, 0.46f, -0.06f, 0.32f, -0.22f, 0.18f, -0.06f, 0.06f, -0.12f });
        float body = Len(x / 0.6f, (y + 0.02f) / 1.0f) * 0.6f - 0.11f;
        float head = Len(x, y - 0.20f) - 0.10f;
        float ears = Poly(ax, y, 0.02f, 0.24f, 0.10f, 0.24f, 0.08f, 0.40f);
        float d = MathF.Min(MathF.Min(wing, body), MathF.Min(head, ears));
        float a = Cover(d, 64);
        if (a <= 0f) return default;
        var c = Rgb(0x14020A);
        float rim = Clamp01(1f - MathF.Abs(d + 0.025f) / 0.03f);
        c = Mix(c, Rgb(0xC81E32), rim * 0.8f);
        return (c.r, c.g, c.b, a);
    });

    /// <summary>Corrompida: tentáculos de corrupção líquida saindo da bola, com gota na ponta.</summary>
    static float[] Tendrils(float seed) => Paint(S, (x, y) =>
    {
        float d = 9f, along = 0f;
        for (int k = 0; k < 7; k++)
        {
            float a0 = MathF.PI / 2f + (k - 3) * 0.55f;          // leque, sem a parte de baixo
            float wav = 0.35f + 0.15f * GemStyle.Hash(k * 7 + (int)seed);
            for (int i = 0; i < 48; i++)
            {
                float u = i / 47f;
                float rr = 0.42f + u * (0.42f + 0.10f * GemStyle.Hash(k * 3 + 1));
                float aa = a0 + MathF.Sin(u * 5f + seed + k) * wav * u;
                float px = MathF.Cos(aa) * rr, py = MathF.Sin(aa) * rr;
                float dd = Len(x - px, y - py) - (0.070f - 0.050f * u);
                if (dd < d) { d = dd; along = u; }
                if (i == 47) { float drop = Len(x - px, y - py) - 0.045f; if (drop < d) { d = drop; along = 1f; } }
            }
        }
        float a = Cover(d, S);
        if (a <= 0f) return default;
        var c = Mix(Rgb(0x2A0848), Rgb(0x8A3ED0), Clamp01(0.4f + along * 0.6f));
        float hl = Clamp01(1f - MathF.Abs(d + 0.022f) / 0.015f) * 0.6f;
        c = Mix(c, Rgb(0xE6C8FF), hl);
        return (c.r, c.g, c.b, a * 0.95f);
    });

    /// <summary>Gelo: véu espectral fluindo (a Mulher da Neve).</summary>
    static float[] Veil(float seed) => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float hood = Clamp01(0.45f + 0.7f * y / Math.Max(r, 0.01f));
        float band = Clamp01((r - 0.46f) / 0.08f) * Clamp01(1f - (r - 0.66f) / 0.28f);
        float n = Fbm(x * 3.0f + seed, y * 1.0f + r * 2.0f - seed);
        float strands = Clamp01((n - 0.52f) * 5f);           // fiapos finos, não névoa
        float a = band * strands * (0.3f + 0.7f * hood) * 0.6f;
        var c = Mix(Rgb(0xB8E4F8), (1f, 1f, 1f), Clamp01((n - 0.5f) * 3f));
        return (c.r, c.g, c.b, a);
    });

    /// <summary>Luz: rosácea de vitral de igreja.</summary>
    static float[] Rosette() => Paint(S, (x, y) =>
    {
        float r = Len(x, y), ang = MathF.Atan2(y, x);
        if (r > 0.97f) return default;
        int ringId = r < 0.30f ? 0 : r < 0.62f ? 1 : 2;
        int sectors = ringId == 0 ? 6 : 12;
        float step = MathF.Tau / sectors;
        float sec = (ang + MathF.PI) / step;
        float edgeA = MathF.Abs(sec - MathF.Round(sec)) * step * r;  // distância à divisa radial
        float edgeR = MathF.Min(MathF.Abs(r - 0.30f), MathF.Min(MathF.Abs(r - 0.62f), MathF.Abs(r - 0.95f)));
        float lead = MathF.Min(edgeA, edgeR);
        int id = (int)MathF.Floor(sec) + ringId * 7;
        int[] pal = { 0xFFFFFF, 0xCFE6FF, 0xFFD9EC, 0xFFF1C8, 0xE2D4FF, 0xD4FFF0 };   // vitral prismático em tons pastel
        var c = Rgb(pal[((id % pal.Length) + pal.Length) % pal.Length]);
        float aa = 0.80f;
        if (lead < 0.022f) { c = Rgb(0xB89A58); aa = 0.95f; }
        return (c.r, c.g, c.b, aa * Cover(r - 0.95f, S));
    });

    /// <summary>Luz: prisma triangular; um feixe branco entra pela esquerda e sai em leque de arco-íris.</summary>
    static float[] PrismScene() => Paint(256, (x, y) =>
    {
        // Coordenadas da peça: x -1..1 (largura 2x a altura), y -1..1.
        float px = x * 2f;
        float tri = PolyN(px, y, new[] { -0.55f, -0.62f, 0.55f, -0.62f, 0f, 0.70f });
        (float r, float g, float b) c = (0, 0, 0); float a = 0f;
        // Feixe branco entrando (da esquerda até a face esquerda do prisma).
        float beamIn = Seg(px, y, -2.0f, -0.25f, -0.28f, 0.02f);
        float bi = MathF.Exp(-beamIn * beamIn / 0.0035f) * Clamp01((px + 2f) / 0.6f);
        if (bi > 0.01f) { c = (1f, 1f, 1f); a = bi; }
        // Leque de arco-íris saindo pela face direita.
        if (px > 0.25f)
        {
            float dx = px - 0.25f, dy = y - 0.0f;
            float ang = MathF.Atan2(dy, dx);
            float k = (ang + 0.05f) / 0.55f;                 // 0..1 através do leque (para baixo)
            if (k > -1f && k < 0f)
            {
                var rb = Hue(-k * 0.8f);
                float fade = Clamp01(1f - dx / 1.8f) * Clamp01(dx / 0.15f);
                float alpha = 0.85f * fade;
                c = Mix(c, rb, alpha / Math.Max(a + alpha, 0.001f)); a = Math.Max(a, alpha);
            }
        }
        // Prisma de cristal facetado por cima.
        float ta = Cover(tri * 0.5f, 256);
        if (ta > 0f)
        {
            float face = px < 0f ? 0.95f : 0.75f;
            var pc = Mix((0.80f, 0.86f, 0.95f), (1f, 1f, 1f), face * Clamp01(0.5f + y));
            float edge = Clamp01(1f - MathF.Abs(tri + 0.02f) / 0.03f);
            pc = Mix(pc, (0.55f, 0.60f, 0.75f), edge * 0.8f);
            float ridge = Clamp01(1f - MathF.Abs(px) / 0.02f) * Clamp01((0.7f - y) / 1.3f);
            pc = Mix(pc, (1f, 1f, 1f), ridge * 0.6f);
            c = Mix(c, pc, ta); a = Math.Max(a, ta * 0.95f);
        }
        return (c.r, c.g, c.b, a);
    });

    /// <summary>Luz: mandala de linhas de luz (dois triângulos + círculos + pontos de brilho).</summary>
    static float[] Mandala() => Paint(256, (x, y) =>
    {
        float d = 9f;
        d = MathF.Min(d, MathF.Abs(Len(x, y) - 0.92f));
        d = MathF.Min(d, MathF.Abs(Len(x, y) - 0.62f));
        for (int k = 0; k < 6; k++)
        {
            float a1 = MathF.PI / 2f + k * MathF.PI / 3f, a2 = a1 + 2f * MathF.PI / 3f;
            d = MathF.Min(d, Seg(x, y, MathF.Cos(a1) * 0.92f, MathF.Sin(a1) * 0.92f, MathF.Cos(a2) * 0.92f, MathF.Sin(a2) * 0.92f));
            d = MathF.Min(d, MathF.Abs(Len(x - MathF.Cos(a1) * 0.92f, y - MathF.Sin(a1) * 0.92f) - 0.07f));
        }
        float line = Clamp01(1f - d / 0.008f);
        float glow = MathF.Exp(-d / 0.03f) * 0.55f;
        float dots = 0f;
        for (int k = 0; k < 6; k++)
        {
            float a1 = MathF.PI / 2f + k * MathF.PI / 3f + MathF.PI / 6f;
            dots = MathF.Max(dots, Clamp01(1f - Len(x - MathF.Cos(a1) * 0.46f, y - MathF.Sin(a1) * 0.46f) / 0.04f));
        }
        var c = Mix((1f, 0.95f, 0.82f), (1f, 1f, 1f), line);
        return (c.r, c.g, c.b, Clamp01(Math.Max(Math.Max(line, glow), dots)) * Clamp01((1f - Len(x, y)) / 0.04f));
    });

    static float[] LightOrb() => Paint(64, (x, y) =>
    {
        float r = Len(x, y);
        float core = Clamp01(1f - r / 0.35f);
        float a = Clamp01(MathF.Pow(Clamp01(1f - r), 2.2f) + core);
        var c = Mix((1f, 0.95f, 0.8f), (1f, 1f, 1f), core);
        return (c.r, c.g, c.b, a);
    });

    /// <summary>Rastro de cometa: branco no centro, bordas em arco-íris, sumindo para trás (para a esquerda).</summary>
    static float[] CometTail() => Paint(S, (x, y) =>
    {
        float along = Clamp01((x + 1f) / 2f);            // 0 atrás .. 1 junto da esfera
        float wid = 0.15f + 0.55f * along;
        float off = y / wid;
        if (MathF.Abs(off) > 1f) return default;
        var c = Mix(Hue(0.5f + off * 0.45f), (1f, 1f, 1f), 1f - MathF.Abs(off));
        float a = along * along * (1f - off * off);
        return (c.r, c.g, c.b, a);
    });

    /// <summary>Luz: coroa solar de raios afiados de comprimentos variados.</summary>
    static float[] Corona() => Paint(256, (x, y) =>
    {
        float r = Len(x, y), ang = MathF.Atan2(y, x);
        const float n = 28f;
        float sec = ang / MathF.Tau * n;
        int id = (int)MathF.Floor(sec);
        float f = sec - id - 0.5f;
        float len = 0.62f + 0.36f * GemStyle.Hash(id * 7 + 1);
        float width = 0.42f * Clamp01(1f - (r - 0.4f) / (len - 0.4f));     // afina até a ponta
        float spike = Clamp01(1f - MathF.Abs(f) / Math.Max(width, 0.001f)) * (r > 0.4f && r < len ? 1f : 0f);
        float core = Clamp01(1f - (r - 0.40f) / 0.22f) * Clamp01((r - 0.3f) / 0.1f);
        float a = Clamp01(spike * 0.95f + core * 0.7f);
        var c = Mix((1f, 0.9f, 0.65f), (1f, 1f, 1f), Clamp01(1f - (r - 0.4f) / 0.5f));
        return (c.r, c.g, c.b, a);
    });

    /// <summary>Luz: auréola dourada (anel com brilho; achatada pelo tamanho do desenho).</summary>
    static float[] Aureola() => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float ring = Clamp01(1f - MathF.Abs(r - 0.68f) / 0.15f);
        float glow = MathF.Exp(-MathF.Abs(r - 0.68f) / 0.16f) * 0.8f;
        // Mais claro na frente (embaixo), como metal polido iluminado; núcleo quase branco.
        float l = Clamp01(0.55f + 0.45f * (-y));
        var c = Mix(Rgb(0xE0A020), Rgb(0xFFF8D0), Clamp01(ring * 0.7f + l * 0.5f));
        float a = Clamp01(Math.Max(ring, glow));
        if (r > 0.98f) a = 0f;
        return (c.r, c.g, c.b, a);
    });

    static float Len3(float x, float y, float z) => MathF.Sqrt(x * x + y * y + z * z);

    /// <summary>Estilo da energia no buraco: 1 luz derretida, 2 brilho na borda, 3 vórtice.</summary>
    internal static int EnergyMode = 2;

    static float[] EnergyTex(Sd shape, int color, float seed) => Paint(S, (x, y) =>
    {
        float d = shape(x, y) - 0.025f;
        float a = Cover(d, S);
        if (a <= 0f) return default;
        var col = Rgb(color);
        var deep = (col.r * 0.45f, col.g * 0.45f, col.b * 0.45f);
        float depth = Clamp01(-d / 0.10f);                    // 0 na borda, 1 por dentro
        bool topEdge = shape(x, y - 0.07f) - 0.025f > 0f;    // borda de cima projeta sombra
        switch (EnergyMode)
        {
            case 2: // brilho na borda: fundo escuro tingido, luz vazando pela borda
            {
                float rim = MathF.Exp(-(-d) / 0.035f);
                var c = Mix(deep, col, rim);
                c = Mix(c, Mix(col, (1f, 1f, 1f), 0.25f), rim * rim * 0.6f);
                float alpha = 0.55f + 0.45f * rim;
                if (topEdge) alpha *= 0.8f;
                return (c.r, c.g, c.b, a * alpha);
            }
            case 3: // vórtice: espiral saturada
            {
                float r = Len(x, y), ang = MathF.Atan2(y, x);
                float sp = MathF.Sin(ang * 3f + r * 14f + seed) * 0.5f + 0.5f;
                float n = Fbm(x * 3f + seed, y * 3f);
                float k = Clamp01(sp * 0.8f + n * 0.4f);
                var c = Mix(deep, col, k);
                c = Mix(c, Mix(col, (1f, 1f, 1f), 0.2f), Clamp01((k - 0.8f) * 4f) * 0.5f);
                return (c.r, c.g, c.b, a * (topEdge ? 0.8f : 1f));
            }
            default: // 1: luz derretida, cor viva e uniforme, núcleo mais quente
            {
                float n = Fbm(x * 2.2f + seed, y * 2.2f - seed);
                float k = Clamp01(0.45f + 0.55f * depth + (n - 0.5f) * 0.35f);
                var c = Mix(deep, col, k);
                c = Mix(c, Mix(col, (1f, 1f, 1f), 0.3f), Clamp01((k - 0.85f) * 5f) * 0.5f);
                return (c.r, c.g, c.b, a * (topEdge ? 0.85f : 1f));
            }
        }
    });

    /// <summary>Rachaduras no fundo do buraco: saem da borda do encaixe em direção ao centro, brilhando na cor da joia.</summary>
    static float[] CracksTex(Sd shape, int color, int seed)
    {
        var rng = new Random(seed);
        var lines = new List<(float x, float y)[]>();
        const int count = 9;
        for (int i = 0; i < count; i++)
        {
            float ang = (i + (float)rng.NextDouble() * 0.6f) / count * MathF.Tau;
            float dx = MathF.Cos(ang), dy = MathF.Sin(ang);
            // Acha a borda do buraco nessa direção (do centro para fora).
            float r0 = 0.02f;
            while (r0 < 0.95f && shape(dx * r0, dy * r0) - 0.025f < 0f) r0 += 0.01f;
            if (r0 < 0.08f || r0 >= 0.93f) continue;
            // Começa um pouco para dentro da borda e anda em direção ao centro.
            float cx = dx * (r0 - 0.02f), cy = dy * (r0 - 0.02f);
            float a = ang + MathF.PI;
            float len = r0 * (0.45f + (float)rng.NextDouble() * 0.4f);
            var pts = new List<(float, float)> { (cx, cy) };
            const int steps = 6;
            for (int k = 0; k < steps; k++)
            {
                a += ((float)rng.NextDouble() - 0.5f) * 1.0f;
                float st = len / steps;
                cx += MathF.Cos(a) * st; cy += MathF.Sin(a) * st;
                pts.Add((cx, cy));
                if (k == 2 && rng.NextDouble() < 0.6)
                {
                    float ba = a + (rng.NextDouble() < 0.5 ? -0.9f : 0.9f);
                    lines.Add(new[] { (cx, cy), (cx + MathF.Cos(ba) * len * 0.3f, cy + MathF.Sin(ba) * len * 0.3f) });
                }
            }
            lines.Add(pts.ToArray());
        }
        return Paint(S, (x, y) =>
        {
            // Só dentro do buraco.
            float inside = shape(x, y) - 0.025f;
            if (inside > 0f) return default;
            float clip = Clamp01(-inside / 0.015f);
            float d = 9f;
            foreach (var pts in lines)
                for (int j = 0; j + 1 < pts.Length; j++)
                {
                    float sd = Seg(x, y, pts[j].x, pts[j].y, pts[j + 1].x, pts[j + 1].y) - 0.013f * (1f - j / (float)pts.Length * 0.6f);
                    d = MathF.Min(d, sd);
                }
            float core = Clamp01(0.5f - d * S * 0.5f);
            float glow = MathF.Exp(-Math.Max(d, 0f) / 0.035f) * 0.8f;
            var c = Mix(Rgb(color), (1f, 1f, 1f), core * 0.45f);
            return (c.r, c.g, c.b, Clamp01(Math.Max(core, glow)) * clip);
        });
    }

    static float[] HoleTex(Sd shape, int dark, int lipColor) => Paint(S, (x, y) =>
    {
        float d = shape(x, y) - 0.025f;
        float a = Cover(d, S);
        if (a <= 0f) return default;
        var c = Mix(Mix(Rgb(dark), (0f, 0f, 0f), 0.4f), Rgb(dark), Clamp01(-d / 0.12f));
        if (shape(x, y - 0.07f) - 0.025f > 0f) c = Mix(c, (0f, 0f, 0f), 0.7f);
        if (shape(x, y + 0.04f) - 0.025f > 0f)
            c = Mix(c, Rgb(lipColor), Clamp01(1f - MathF.Abs(d + 0.012f) / 0.018f) * 0.8f);
        return (c.r, c.g, c.b, a);
    });

    static float[] ShadowTex(Sd shape) => Paint(S, (x, y) =>
        (0f, 0f, 0f, Clamp01(1f - (shape(x, y) + 0.02f) / 0.14f) * 0.75f));

    // ───────────────────────── auras ─────────────────────────

    static float[] Halo(int inner, int outer) => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float f = Clamp01(1f - (r - 0.30f) / 0.70f);
        var c = Mix(Rgb(outer), Rgb(inner), Clamp01(1f - (r - 0.3f) / 0.5f));
        return (c.r, c.g, c.b, f * f * (3f - 2f * f) * 0.85f);
    });

    /// <summary>Paleta da luz do jogo para h em 0..1 (cíclica): azul-esverdeado → verde-lima → amarelo-pálido → volta.
    /// Era um arco-íris; só os efeitos da Luz usam.</summary>
    static (float r, float g, float b) Hue(float h)
    {
        h -= MathF.Floor(h);
        float k = 1f - MathF.Abs(h * 2f - 1f);           // 0 → 1 → 0
        var teal = (0.20f, 0.78f, 0.66f); var lime = (0.55f, 0.92f, 0.35f); var pale = (0.95f, 1f, 0.62f);
        return k < 0.5f ? Mix(teal, lime, k * 2f) : Mix(lime, pale, k * 2f - 1f);
    }

    /// <summary>Raios de luz branca que se abrem em arco-íris nas bordas (dispersão de prisma).</summary>
    static float[] PrismBeams() => Paint(S, (x, y) =>
    {
        float r = Len(x, y), ang = MathF.Atan2(y, x);
        const float rays = 9f;
        float sec = ang / MathF.Tau * rays;
        float f = sec - MathF.Floor(sec);                      // 0..1 dentro de cada setor
        float w = 0.07f + 0.05f * GemStyle.Hash((int)MathF.Floor(sec) + 3);   // largura varia por raio
        float off = (f - 0.5f) / w;                             // posição através do raio
        float core = MathF.Exp(-off * off * 2.2f);
        float edge = MathF.Exp(-(MathF.Abs(off) - 1.3f) * (MathF.Abs(off) - 1.3f) * 3f) * 0.75f;
        float fall = Clamp01(1f - (r - 0.3f) / 0.7f) * Clamp01((r - 0.22f) / 0.12f);
        var rainbow = Hue(0.5f + off * 0.18f + r * 0.2f);
        var c = Mix(Mix((1f, 1f, 1f), rainbow, 0.85f), (1f, 1f, 1f), core);
        float a = Clamp01(core + edge) * fall * fall;
        return (c.r, c.g, c.b, a * 0.95f);
    });

    /// <summary>Anel prismático fino em volta (as cores giram pelo ângulo).</summary>
    static float[] PrismRing() => Paint(S, (x, y) =>
    {
        float r = Len(x, y), ang = MathF.Atan2(y, x);
        float ring = MathF.Exp(-((r - 0.78f) / 0.035f) * ((r - 0.78f) / 0.035f));
        var c = Mix(Hue(ang / MathF.Tau + 0.5f), (1f, 1f, 1f), 0.35f);
        return (c.r, c.g, c.b, ring * 0.7f);
    });

    /// <summary>Névoa de sangue em fiapos (gira na tela).</summary>
    static float[] Mist(float seed, int dark, int light) => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float ring = Clamp01((r - 0.32f) / 0.18f) * Clamp01(1f - (r - 0.55f) / 0.45f);
        float ang = MathF.Atan2(y, x);
        // Fiapos alongados ao redor (ruído em coordenadas polares).
        float n = Fbm(MathF.Cos(ang) * 2.2f + seed, MathF.Sin(ang) * 2.2f + r * 3.5f - seed);
        float w = Clamp01((n - 0.42f) * 3f);
        var c = Mix(Rgb(dark), Rgb(light), Clamp01((n - 0.4f) * 2.5f));
        return (c.r, c.g, c.b, ring * w * 0.9f);
    });

    /// <summary>Corrupção líquida: borda de bolha irregular e brilhante.</summary>
    static float[] Liquid(float seed, int dark, int light) => Paint(S, (x, y) =>
    {
        float r = Len(x, y), ang = MathF.Atan2(y, x);
        float n = Fbm(MathF.Cos(ang) * 1.6f + seed, MathF.Sin(ang) * 1.6f - seed);
        float edge = 0.62f + (n - 0.5f) * 0.42f;
        float d = r - edge;
        float a = Clamp01(0.5f - d * S * 0.5f) * Clamp01((r - 0.3f) / 0.05f);
        if (a <= 0f) return default;
        var c = Mix(Rgb(dark), Rgb(light), Clamp01(1f + d / 0.12f) * 0.6f);
        // Reflexo na borda de cima, como líquido brilhante.
        float hl = Clamp01(1f - MathF.Abs(d + 0.035f) / 0.02f) * Clamp01(y / Math.Max(r, 0.001f) + 0.2f);
        c = Mix(c, (1f, 0.92f, 1f), hl * 0.7f);
        return (c.r, c.g, c.b, a * 0.92f);
    });

    /// <summary>Fogo roxo em volta, com labaredas mais altas em cima.</summary>
    static float[] Fire(float seed) => Paint(S, (x, y) =>
    {
        float r = Len(x, y), ang = MathF.Atan2(y, x);
        float up = Clamp01(y / Math.Max(r, 0.001f));
        // Labaredas: altura varia pelo ângulo (ruído), bem mais altas em cima.
        float tongue = Fbm(MathF.Cos(ang) * 3.4f + seed, MathF.Sin(ang) * 3.4f + seed * 1.7f);
        tongue = Clamp01((tongue - 0.30f) * 1.9f);
        float h = 0.05f + 0.50f * tongue * tongue * (0.30f + 0.70f * up * up);
        float edge = 0.46f + h;
        float k = Clamp01((edge - r) / Math.Max(h + 0.06f, 0.06f));
        if (k <= 0f) return default;
        float turb = Fbm(x * 6f + seed, y * 4f - seed);
        var c = Mix(Rgb(0x4A0E86), Rgb(0xB24CFF), Clamp01(k * 1.5f));
        c = Mix(c, Rgb(0xF6DEFF), Clamp01((k - 0.55f) * 2.4f) * (0.6f + 0.4f * turb));
        return (c.r, c.g, c.b, Clamp01(k * 3f) * 0.97f);
    });

    /// <summary>Miasma: fumaça venenosa roxa em volta, com fiapos esverdeados.</summary>
    static float[] Miasma(float seed, int dark, int light, int wisp = 0x6AE03A) => Paint(S, (x, y) =>
    {
        float r = Len(x, y);
        float n = Fbm(x * 2.4f + seed, y * 2.4f - seed * 0.7f);
        float body = Clamp01(1f - (r - 0.30f) / 0.70f) * Clamp01((r - 0.18f) / 0.15f);
        float wisps = Clamp01((n - 0.35f) * 2.2f);
        float a = body * (0.45f + 0.55f * wisps) * 0.9f;
        if (a <= 0f) return default;
        var c = Mix(Rgb(dark), Rgb(light), Clamp01(n * 1.3f - 0.25f));
        float g = Clamp01(1f - MathF.Abs(Fbm(x * 5f - seed, y * 5f) - 0.5f) / 0.04f) * 0.5f;
        c = Mix(c, Rgb(wisp), g * wisps);
        return (c.r, c.g, c.b, a);
    });

    static float[] Ember() => Paint(P, (x, y) =>
    {
        float r = Len(x, y);
        float a = MathF.Pow(Clamp01(1f - r), 2f);
        var c = Mix(Rgb(0xA040FF), Rgb(0xFFE8FF), Clamp01(1f - r * 1.6f));
        return (c.r, c.g, c.b, a);
    });

    // ───────────────────────── utilidades ─────────────────────────

    static float[] Paint(int size, Func<float, float, (float r, float g, float b, float a)> f)
    {
        var px = new float[size * size * 4];
        const int ss = 3;
        for (int j = 0; j < size; j++)
        for (int i = 0; i < size; i++)
        {
            float r = 0, g = 0, b = 0, a = 0;
            for (int sj = 0; sj < ss; sj++)
            for (int si = 0; si < ss; si++)
            {
                float x = ((i + (si + 0.5f) / ss) / size) * 2f - 1f;
                float y = ((j + (sj + 0.5f) / ss) / size) * 2f - 1f;
                var c = f(x, y);
                r += c.r * c.a; g += c.g * c.a; b += c.b * c.a; a += c.a;
            }
            int o = (j * size + i) * 4;
            px[o + 3] = a / (ss * ss);
            if (a > 0f) { px[o] = r / a; px[o + 1] = g / a; px[o + 2] = b / a; }
        }
        Bleed(px, size);
        return px;
    }

    // Espalha a cor das bordas nos pixels transparentes (evita contorno escuro nos mipmaps).
    static void Bleed(float[] px, int size)
    {
        for (int pass = 0; pass < 6; pass++)
        {
            var src = (float[])px.Clone();
            for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                int o = (j * size + i) * 4;
                if (src[o + 3] > 0.004f || src[o] + src[o + 1] + src[o + 2] > 0f) continue;
                float r = 0, g = 0, b = 0; int n = 0;
                for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int x = i + di, y = j + dj;
                    if (x < 0 || y < 0 || x >= size || y >= size) continue;
                    int q = (y * size + x) * 4;
                    if (src[q + 3] <= 0.004f && src[q] + src[q + 1] + src[q + 2] <= 0f) continue;
                    r += src[q]; g += src[q + 1]; b += src[q + 2]; n++;
                }
                if (n > 0) { px[o] = r / n; px[o + 1] = g / n; px[o + 2] = b / n; }
            }
        }
    }

    static float Noise(float x, float y)
    {
        int xi = (int)MathF.Floor(x), yi = (int)MathF.Floor(y);
        float fx = x - xi, fy = y - yi;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        float H(int a, int b) => GemStyle.Hash(a * 73856093 ^ b * 19349663);
        float v0 = H(xi, yi) + (H(xi + 1, yi) - H(xi, yi)) * fx;
        float v1 = H(xi, yi + 1) + (H(xi + 1, yi + 1) - H(xi, yi + 1)) * fx;
        return v0 + (v1 - v0) * fy;
    }

    static float Fbm(float x, float y)
    {
        float s = 0, amp = 0.5f, norm = 0;
        for (int o = 0; o < 4; o++) { s += Noise(x, y) * amp; norm += amp; x *= 2.03f; y *= 2.03f; amp *= 0.5f; }
        return s / norm;
    }

    static void Rot(float x, float y, float a, out float px, out float py)
    {
        float c = MathF.Cos(a), s = MathF.Sin(a);
        px = x * c - y * s; py = x * s + y * c;
    }

    static float Seg(float px, float py, float ax, float ay, float bx, float by)
    {
        float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
        float h = Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
        return Len(pax - bax * h, pay - bay * h);
    }

    static float Box(float x, float y, float hx, float hy)
    {
        float dx = MathF.Abs(x) - hx, dy = MathF.Abs(y) - hy;
        return Len(MathF.Max(dx, 0f), MathF.Max(dy, 0f)) + MathF.Min(MathF.Max(dx, dy), 0f);
    }

    static float Poly(float x, float y, float ax, float ay, float bx, float by, float cx, float cy)
        => PolyN(x, y, new[] { ax, ay, bx, by, cx, cy });

    // Distância com sinal a um polígono qualquer (Inigo Quilez).
    static float PolyN(float px, float py, float[] v)
    {
        int n = v.Length / 2;
        float d = Sq(px - v[0]) + Sq(py - v[1]);
        float s = 1f;
        for (int i = 0, j = n - 1; i < n; j = i, i++)
        {
            float ex = v[j * 2] - v[i * 2], ey = v[j * 2 + 1] - v[i * 2 + 1];
            float wx = px - v[i * 2], wy = py - v[i * 2 + 1];
            float h = Clamp01((wx * ex + wy * ey) / (ex * ex + ey * ey));
            d = MathF.Min(d, Sq(wx - ex * h) + Sq(wy - ey * h));
            bool c1 = py >= v[i * 2 + 1], c2 = py < v[j * 2 + 1], c3 = ex * wy > ey * wx;
            if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
        }
        return s * MathF.Sqrt(d);
    }

    static float SMin(float a, float b, float k)
    {
        float h = Clamp01(0.5f + 0.5f * (b - a) / k);
        return b + (a - b) * h - k * h * (1f - h);
    }

    static float Cover(float d, int size) => Clamp01(0.5f - d * size * 0.5f);
    static float Len(float x, float y) => MathF.Sqrt(x * x + y * y);
    static float Sq(float v) => v * v;
    static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    static (float r, float g, float b) Rgb(int hex) => (((hex >> 16) & 255) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f);
    static (float r, float g, float b) Mix((float r, float g, float b) a, (float r, float g, float b) b, float t)
        => (a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t);
}
