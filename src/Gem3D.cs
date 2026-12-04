using System;
using System.Collections.Generic;
using System.Numerics;

namespace CorrenteRapida;

/// <summary>
/// Motor 3D bem simples (por software) para o estilo 3D: monta pedras lapidadas a partir de um
/// contorno (mesa, coroa e pavilhão), gira e rasteriza com sombreamento por faceta.
/// Os quadros saem no mesmo formato das texturas de GemArt (RGBA float, linha 0 embaixo).
/// </summary>
internal static class Gem3D
{
    internal sealed class Mesh
    {
        public readonly List<Vector3> V = new();
        public readonly List<(int a, int b, int c, int kind)> F = new();   // kind: 0 faceta, 1 mesa
    }

    internal sealed class GemMat
    {
        public Vector3 Base;        // cor da pedra
        public Vector3 Deep;        // cor no fundo (mesa)
        public float Sparkle = 0.35f;
        public bool Edges = true;       // linhas claras entre as facetas (pedras); metal liso não tem
        public bool Metal;              // metal: reflexo de ambiente forte e colorido pela própria cor
        public bool Matte;              // fosco/orgânico (chifre, tecido, pele): difuso + brilho suave
        public Vector3 Alt;             // cor das faces kind 2 (ex.: forro da gola)
        public Vector3 Rim;             // contraluz (cor do elemento)
        public float Gloss = 0.3f;
        public float SpecPow = 24f;
        public bool Clear;              // gelo/vidro: mesa lisa e escura (transparente), sem o leque do brilhante     // brilho mais fino quanto maior (gosma molhada)
        public float Ambient = 0.18f;
        public bool Fire;               // diamante: reflexos com as cores do arco-íris (dispersão)
    }

    // Ruído 3D simples (valor) para a superfície da pedra.
    static float H3(int x, int y, int z) { uint h = (uint)(x * 374761393 + y * 668265263 + z * 1274126177); h = (h ^ (h >> 13)) * 1274126177u; return (h ^ (h >> 16)) / (float)uint.MaxValue; }
    internal static float Noise3(Vector3 p)
    {
        int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z);
        float fx = p.X - x, fy = p.Y - y, fz = p.Z - z;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); fz = fz * fz * (3 - 2 * fz);
        float L(float a, float b, float t) => a + (b - a) * t;
        return L(L(L(H3(x, y, z), H3(x + 1, y, z), fx), L(H3(x, y + 1, z), H3(x + 1, y + 1, z), fx), fy),
                 L(L(H3(x, y, z + 1), H3(x + 1, y, z + 1), fx), L(H3(x, y + 1, z + 1), H3(x + 1, y + 1, z + 1), fx), fy), fz);
    }
    static float Fbm3(Vector3 p) { float s = 0f, a = 0.5f; for (int i = 0; i < 4; i++) { s += a * Noise3(p); p *= 2.03f; a *= 0.5f; } return s; }

    /// <summary>
    /// Gosma viva: esfera de líquido preto e viscoso com fibras em relevo que escorrem e se torcem.
    /// phase 0..1 fecha um ciclo (os quadros emendam). Brilho molhado, borda com reflexo colorido.
    /// </summary>
    static float Sq(float x) => x * x;
    static float Sm(float a, float b, float x) { float t = Math.Clamp((x - a) / (b - a), 0f, 1f); return t * t * (3f - 2f * t); }

    /// <summary>Brilho azul preso no miolo da pedra (como luz por baixo do gelo), mais forte no centro.</summary>
    /// <summary>Veias orgânicas acesas numa esfera (ruído em cristas): galhos finos ramificando, mais grossos no meio.</summary>
    internal static float[] Veins(int n, float R, int seed, Vector3 col, Vector3 hot)
    {
        var px = new float[n * n * 4];
        var off = new Vector3(seed * 1.7f, seed * 3.1f, seed * 0.9f);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float u = (i + 0.5f) / n * 2f - 1f, v = (j + 0.5f) / n * 2f - 1f;
                float q = u * u + v * v; if (q >= R * R) continue;
                var P = new Vector3(u, v, MathF.Sqrt(R * R - q)) / R;
                var w = new Vector3(Fbm3(P * 1.6f + off), Fbm3(P * 1.6f + off + new Vector3(5f)), 0f) - new Vector3(0.5f, 0.5f, 0f);
                float r1 = 1f - MathF.Abs(2f * Fbm3(P * 2.6f + w * 1.2f + off) - 1f);
                float r2 = 1f - MathF.Abs(2f * Fbm3(P * 5.5f + w * 0.8f + off * 1.3f) - 1f);
                float main = MathF.Pow(r1, 14f), fine = MathF.Pow(r2, 22f) * 0.6f;
                float core = Math.Clamp(main + fine, 0f, 1f);
                float glow = MathF.Pow(r1, 5f) * 0.35f;
                float limb = Sm(0.05f, 0.35f, P.Z);
                float a = Math.Clamp(core + glow, 0f, 1f) * limb;
                if (a < 0.004f) continue;
                var c = Vector3.Lerp(col * 0.6f, hot, Math.Clamp(core * 1.2f, 0f, 1f));
                int o = (j * n + i) * 4;
                px[o] = c.X; px[o + 1] = c.Y; px[o + 2] = c.Z; px[o + 3] = a;
            }
        return px;
    }


    /// <summary>Superfície em grade (u, v em 0..1) — tecido, membranas.</summary>
    internal static Mesh Sheet(Func<float, float, Vector3> f, int nu, int nv, int kind = 0)
    {
        var m = new Mesh();
        for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) m.V.Add(f(i / (float)nu, j / (float)nv));
        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                int a = j * (nu + 1) + i, b = a + 1, c = a + nu + 2, d = a + nu + 1;
                m.F.Add((a, b, c, kind)); m.F.Add((a, c, d, kind));
            }
        return m;
    }

    /// <summary>Briolette: gota toda facetada (sem mesa), sólido de revolução com poucas divisões.</summary>
    internal static Mesh Briolette(int seg = 10, int rings = 7)
    {
        var m = Sheet((u, v) =>
        {
            float th = u * MathF.Tau + v * 0.6f, y = 0.92f - 1.84f * v, k = v;
            float r = k < 0.6f ? 0.60f * MathF.Pow(k / 0.6f, 1.1f) : 0.60f * MathF.Sqrt(MathF.Max(0f, 1f - MathF.Pow((k - 0.6f) / 0.4f, 2f)));
            return new Vector3(MathF.Cos(th) * r, y, MathF.Sin(th) * r);
        }, seg, rings);
        return m;
    }

    /// <summary>Compõe b por cima de a (mesmo tamanho, formato RGBA float).</summary>
    internal static float[] Over(float[] a, float[] b)
    {
        var r = (float[])a.Clone();
        for (int i = 0; i < r.Length; i += 4)
        {
            float ba = b[i + 3]; if (ba <= 0f) continue;
            float aa = r[i + 3], oa = ba + aa * (1f - ba);
            for (int k = 0; k < 3; k++) r[i + k] = (b[i + k] * ba + r[i + k] * aa * (1f - ba)) / Math.Max(oa, 1e-5f);
            r[i + 3] = oa;
        }
        return r;
    }

    /// <summary>
    /// Opala branca: pedra leitosa e reluzente (luz "envolvente", sem lado escuro duro), com manchas de
    /// cores do arco-íris que mudam conforme a curvatura (jogo de cores) e brilho polido.
    /// </summary>
    /// <summary>
    /// Esfera de pura energia de luz (sem superfície de pedra): núcleo incandescente, filamentos de luz
    /// correndo em redemoinho e borda prismática. phase em [0,1) fecha o ciclo da animação.
    /// </summary>
    internal static float[] LightOrb(int n, float radius, float phase = 0f)
    {
        // Um sol: superfície fervendo com manchas claras e faixas mais quentes (alto contraste), pontos
        // ativos incandescentes, borda acesa, coroa em chamas e plumas de plasma se soltando.
        // Paleta da Luz: branco predominante, dourado claro só nas faixas escuras.
        var px = new float[n * n * 4];
        float R = radius * 0.84f;
        var off = new Vector3(3.7f, 1.9f, 0.4f);
        float pa = phase * MathF.Tau;
        (float patch, float hot) Surf(Vector3 P, float s, float lat)
        {
            float th = s * 0.6f * (1f + 0.5f * (1f - lat * lat));   // gira mais rápido no equador
            float c = MathF.Cos(th), sn = MathF.Sin(th);
            var Q = new Vector3(P.X * c + P.Z * sn, P.Y, -P.X * sn + P.Z * c);
            // Além de girar, o plasma muda de forma (ferve): cada escala evolui num ritmo, a fina mais rápido.
            var e1 = new Vector3(0f, 0f, s * 1.3f); var e2 = new Vector3(0f, 0f, s * 2.6f); var e3 = new Vector3(0f, 0f, s * 5.0f);
            var warp = new Vector3(Fbm3(Q * 2.0f + off + e1), Fbm3(Q * 2.0f - off - e1), Fbm3(Q * 2.0f + off * 0.5f + e1)) - new Vector3(0.5f);
            float big = Fbm3(Q * 3.4f + warp * 1.5f + off + e1);
            float fine = Fbm3(Q * 7.5f + warp * 0.8f + off * 2f + e2);
            float hot = Fbm3(Q * 3.1f + new Vector3(7f, 2f, 5f) + e1);
            return (big * 0.6f + fine * 0.55f + (Fbm3(Q * 16f + warp + off * 3f + e3) - 0.5f) * 0.35f, hot);
        }
        // Campo de chamas da borda subindo em ciclo (duas amostras misturadas).
        float Corona(float ang, float r)
        {
            var b = new Vector3(MathF.Cos(ang) * 2.2f, MathF.Sin(ang) * 2.2f, 0f);
            float a0 = Fbm3(b + new Vector3(0, 0, r * 6f - phase * 4.0f) + off);
            float a1 = Fbm3(b + new Vector3(0, 0, r * 6f - (phase - 1f) * 4.0f) + off);
            return a0 + (a1 - a0) * phase;
        }
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float d = MathF.Sqrt(u * u + v * v);
                if (d > 0.999f) continue;
                float ang = MathF.Atan2(v, u);
                Vector3 col = Vector3.Zero; float a = 0f;
                if (d < R + 1.5f / n)
                {
                    float uu = u / R, vv = v / R, q = MathF.Min(uu * uu + vv * vv, 0.999f);
                    var P = new Vector3(uu, vv, MathF.Sqrt(1f - q));
                    var (pA, hA) = Surf(P, phase, vv);
                    var (pB, hB) = Surf(P, phase - 1f, vv);
                    float f = pA + (pB - pA) * phase, hot = hA + (hB - hA) * phase;
                    float patch = Math.Clamp((f - 0.40f) / 0.30f, 0f, 1f); patch = patch * patch * (3f - 2f * patch);
                    float spot = MathF.Pow(Math.Clamp((hot - 0.60f) * 6f, 0f, 1f), 2f);    // regiões ativas incandescentes
                    float rim = MathF.Pow(1f - P.Z, 2.5f);                                  // borda acesa
                    float I = Math.Clamp(0.20f + 0.85f * patch + spot * 0.8f + rim * 0.55f, 0f, 1.3f);
                    var dark = new Vector3(0.62f, 0.90f, 0.34f);    // paleta da luz do jogo: faixas verde-lima
                    var mid = new Vector3(0.94f, 1f, 0.66f);         // amarelo-pálido
                    col = I < 0.55f ? Vector3.Lerp(dark, mid, I / 0.55f) : Vector3.Lerp(mid, Vector3.One, Math.Clamp((I - 0.55f) / 0.45f, 0f, 1f));
                    col *= 0.92f + 0.10f * Math.Min(I, 1f);
                    a = Math.Clamp((R - d) * n * 0.5f + 0.5f, 0f, 1f);
                }
                if (d > R * 0.94f)
                {
                    float rr = (d - R) / R;
                    // Coroa em chamas: línguas irregulares em volta de todo o disco.
                    float cf = Corona(ang, MathF.Max(rr, 0f));
                    float reach = 0.06f + 0.16f * MathF.Pow(Math.Clamp(cf * 1.3f - 0.2f, 0f, 1f), 1.6f);
                    float g = MathF.Exp(-MathF.Max(0f, rr) / reach) * (0.55f + 0.6f * cf);
                    // Plumas de plasma: arcos esfumaçados que sobem da borda e se desfazem.
                    for (int k = 0; k < 3; k++)
                    {
                        float ak = k * 2.25f + 0.9f + 0.2f * MathF.Sin(pa * 2f + k);
                        var basePt = new Vector2(MathF.Cos(ak), MathF.Sin(ak)) * R;
                        float h = R * (0.18f + 0.06f * Hash1(k)) * (0.70f + 0.30f * MathF.Sin(pa * 3f + k * 2f));
                        var pnt = new Vector2(u, v);
                        // Turbulência: o arco não é um anel liso, é gás.
                        var tw = new Vector2(Fbm3(new Vector3(u * 6f + MathF.Cos(pa) * 0.8f, v * 6f + MathF.Sin(pa) * 0.8f, k)) - 0.5f, Fbm3(new Vector3(u * 6f + 9f + MathF.Sin(pa) * 0.8f, v * 6f + MathF.Cos(pa) * 0.8f, k)) - 0.5f) * 0.08f;
                        float dd = MathF.Abs(Vector2.Distance(pnt + tw, basePt) - h);
                        float dens = Fbm3(new Vector3(u * 9f + MathF.Cos(pa * 2f) * 0.6f, v * 9f + MathF.Sin(pa * 2f) * 0.6f, k * 3f)) * 1.4f;
                        if (d > R) g += MathF.Exp(-Sq(dd / 0.045f)) * Math.Clamp(dens - 0.15f, 0f, 1f) * 0.9f;
                        // Plasma que se solta da ponta da pluma e voa para fora, se dissolvendo.
                        float tt = (phase * 2f + k * 0.33f) % 1f;
                        var blob = basePt * (1f + 0.10f + tt * 0.22f) + new Vector2(-basePt.Y, basePt.X) * 0.12f * tt;
                        float br = 0.05f * (1f + 0.6f * tt);
                        g += MathF.Exp(-Vector2.DistanceSquared(pnt + tw * 1.5f, blob) / (br * br)) * (1f - tt) * 0.7f;
                    }
                    g *= Math.Clamp((0.999f - d) / 0.08f, 0f, 1f);
                    if (g > 0f)
                    {
                        var gc = Vector3.Lerp(new Vector3(0.22f, 0.78f, 0.62f), new Vector3(0.90f, 1f, 0.66f), Math.Clamp(g - 0.2f, 0f, 1f));   // plumas: ponta azul-esverdeada, base amarelo-lima
                        float ga = Math.Clamp(g, 0f, 1f);
                        col = col * a + gc * ga * (1f - a);   // pré-multiplicada
                        a = a + ga * (1f - a);
                        if (a > 0f) col /= a;
                    }
                }
                if (a <= 0f) continue;
                int o = (y * n + x) * 4;
                px[o] = Math.Clamp(col.X, 0f, 1f); px[o + 1] = Math.Clamp(col.Y, 0f, 1f); px[o + 2] = Math.Clamp(col.Z, 0f, 1f);
                px[o + 3] = a;
            }
        return px;
    }

    const float StormRing = 0.56f;   // raio do anel na textura (os arcos saem para fora dele)

    /// <summary>Esfera de raio: interior azul-escuro com fiapos girando, anel elétrico branco-ciano muito
    /// brilhante na borda (tremula e corre em volta) e filamentos finos soltos no espaço. phase 0..1 fecha o loop.</summary>
    internal static float[] StormOrb(int n, float radius, float phase)
    {
        var px = new float[n * n * 4];
        float R = StormRing, pa = phase * MathF.Tau;
        float Mix(Func<float, float> f) { float a = f(phase), b = f(phase - 1f); return a + (b - a) * phase; }
        // Tentáculos de plasma: saem do núcleo e tocam a casca, cada um numa direção 3D que passeia devagar e
        // ondula ao longo do caminho (frequências inteiras de pa: fecha o loop). Os de trás ficam mais apagados.
        const int NT = 9, SG = 14;
        var tseg = new List<(Vector2 a, Vector2 b, float w, float lum, float rho)>();
        var tips = new List<(Vector2 p, float lum)>();
        for (int k = 0; k < NT; k++)
        {
            float h1 = Hash1(k + 300), h2 = Hash1(k + 400), h3 = Hash1(k + 500);
            float az = h1 * MathF.Tau + 0.45f * MathF.Sin(pa * (1 + k % 2) + h2 * 6f);
            float el = (h2 - 0.5f) * 2.4f + 0.35f * MathF.Sin(pa + h3 * 6f);
            var dir = new Vector3(MathF.Cos(el) * MathF.Cos(az), MathF.Sin(el) * 0.9f, MathF.Cos(el) * MathF.Sin(az));
            dir = Vector3.Normalize(dir);
            var side = Vector3.Normalize(Vector3.Cross(dir, MathF.Abs(dir.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX));
            var up = Vector3.Cross(dir, side);
            Vector3 prev = Vector3.Zero;
            for (int i = 1; i <= SG; i++)
            {
                float rho = i / (float)SG;
                // ondulação ao longo do tentáculo, correndo para fora com o tempo
                float wg = MathF.Sin(rho * 7f - pa * 2f + k * 1.3f) * 0.16f * MathF.Sin(rho * MathF.PI);
                float wg2 = MathF.Cos(rho * 5f - pa * 3f + k * 2.1f) * 0.10f * MathF.Sin(rho * MathF.PI);
                var q = Vector3.Normalize(dir + side * wg + up * wg2) * rho;
                float lum = 0.55f + 0.45f * (q.Z + 1f) * 0.5f;   // de trás (z<0) mais apagado
                float w = 0.012f + 0.018f * rho * rho;            // engrossa perto da casca
                tseg.Add((new Vector2(prev.X, prev.Y) * R, new Vector2(q.X, q.Y) * R, w, lum, rho));
                prev = q;
            }
            tips.Add((new Vector2(prev.X, prev.Y) * R, 0.55f + 0.45f * (prev.Z + 1f) * 0.5f));
        }
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float r = MathF.Sqrt(u * u + v * v), an = MathF.Atan2(v, u);
                var acc = Vector3.Zero; float al = 0f;
                void Over(Vector3 c, float a) { a = Math.Clamp(a, 0f, 1f); acc = acc * (1f - a) + c * a; al = al * (1f - a) + a; }
                float ca = MathF.Cos(an), sa = MathF.Sin(an);
                // Brilho ciano em volta do anel.
                float d = r - R;
                float glowOut = MathF.Exp(-MathF.Max(d, 0f) / (R * 0.16f)) * (d > 0 ? 1f : 0f);
                // Interior: plasma escuro com núcleo branco e tentáculos de energia ligando o núcleo à casca.
                if (r < R)
                {
                    float zz = MathF.Sqrt(MathF.Max(0f, R * R - r * r)) / R;
                    float fres = MathF.Pow(1f - zz, 2.2f);
                    var P2 = new Vector2(u, v);
                    // névoa de plasma girando em 3D (fraca), dá fundo ao globo
                    var P = new Vector3(u / R, v / R, zz);
                    var Q = new Vector3(P.X * MathF.Cos(pa) + P.Z * MathF.Sin(pa), P.Y, -P.X * MathF.Sin(pa) + P.Z * MathF.Cos(pa));
                    float fog = Mix(sh => Fbm3(Q * 2.2f + new Vector3(0, 0, sh)));
                    var col = new Vector3(0.01f, 0.03f, 0.10f) + new Vector3(0.10f, 0.25f, 0.65f) * fog * 0.6f;
                    col += new Vector3(0.25f, 0.55f, 1f) * fres * 0.9f;
                    // tentáculos
                    float tc = 0f, tg = 0f;
                    foreach (var (a, b, w, lum, rho) in tseg)
                    {
                        var ab = b - a; float l2 = ab.LengthSquared(); if (l2 < 1e-8f) continue;
                        float tt = Math.Clamp(Vector2.Dot(P2 - a, ab) / l2, 0f, 1f);
                        float dd = (P2 - (a + ab * tt)).Length();
                        if (dd > w * 6f) continue;
                        float pulse = (0.65f + 0.35f * MathF.Sin(rho * 12f - pa * 4f)) * Math.Clamp((rho - 0.15f) / 0.3f, 0f, 1f);   // pulsos correndo para fora; somem perto da joia
                        tc = MathF.Max(tc, MathF.Exp(-Sq(dd / w)) * lum * pulse);
                        tg = MathF.Max(tg, MathF.Exp(-Sq(dd / (w * 4f))) * lum * 0.5f);
                    }
                    col += new Vector3(0.30f, 0.60f, 1f) * tg + new Vector3(0.85f, 0.95f, 1f) * tc * 1.3f;
                    // onde o tentáculo toca a casca, a casca acende
                    foreach (var (tp, lum) in tips)
                        col += new Vector3(0.6f, 0.85f, 1f) * MathF.Exp(-(P2 - tp).LengthSquared() / (R * R * 0.012f)) * lum * 0.9f;
                    // fundo escurecido em volta do centro: é onde a joia de raio fica, e ela precisa de contraste
                    col *= 1f - 0.55f * MathF.Exp(-Sq(r / (R * 0.42f)));
                    Over(col, 0.94f * Math.Clamp((R - r) / (R * 0.02f), 0f, 1f));
                }
                // Anel: intensidade varia ao longo da volta e corre em volta (rotação inteira = loop).
                float ring0 = Mix(sh => Fbm3(new Vector3(MathF.Cos(an - pa) * 3f, MathF.Sin(an - pa) * 3f, sh * 2f)));
                float thick = R * (0.035f + 0.04f * ring0);
                float wob = (ring0 - 0.5f) * R * 0.05f;
                float core = MathF.Exp(-Sq((r - R - wob) / thick));
                float halo = MathF.Exp(-Sq((r - R - wob) / (thick * 3.5f))) * 0.6f;
                // Estalos: cristas finas de ruído coladas no anel.
                float cr = Mix(sh => Fbm3(new Vector3(ca * 6f, sa * 6f, r * 9f + sh * 4f)));
                float crackle = MathF.Exp(-MathF.Abs(cr - 0.5f) * 40f) * MathF.Exp(-Sq((r - R) / (R * 0.18f)));
                float I = core * (0.8f + 0.6f * ring0) + crackle * 0.15f;   // estalos bem leves: fortes pareciam sujeira
                if (glowOut > 0f) Over(new Vector3(0.25f, 0.6f, 1f), glowOut * 0.45f);
                Over(new Vector3(0.35f, 0.70f, 1f), halo);
                Over(Vector3.Lerp(new Vector3(0.45f, 0.80f, 1f), new Vector3(0.95f, 0.98f, 1f), Math.Clamp(I, 0f, 1f)), Math.Clamp(I, 0f, 1f));
                if (al < 0.003f) continue;
                int o = (y * n + x) * 4;
                px[o] = Math.Min(1f, acc.X / al); px[o + 1] = Math.Min(1f, acc.Y / al); px[o + 2] = Math.Min(1f, acc.Z / al); px[o + 3] = Math.Clamp(al, 0f, 1f);
            }
        return px;
    }

    // Raio em zigue-zague (⚡) para a joia da Tempestade, em unidades do raio da esfera (y para cima).
    static readonly Vector2[] BoltPoly =
    {
        new(0.12f, 0.46f), new(-0.17f, -0.02f), new(-0.01f, -0.02f), new(-0.12f, -0.46f), new(0.18f, 0.06f), new(0.02f, 0.06f),
    };

    // ───────── joia da Tempestade (várias opções em teste) ─────────
    internal sealed class Rng { int s; public Rng(int seed) { s = seed; } public float F() { s = unchecked(s * 1103515245 + 12345); return ((s >> 8) & 0xFFFF) / 65535f; } }

    internal static void Fractal(List<(Vector2 a, Vector2 b, float w, float lum)> segs, Rng rn, Vector2 a, Vector2 b, float disp, int depth, float w0, float w1, float lum, int branches)
    {
        if (depth == 0) { segs.Add((a, b, (w0 + w1) * 0.5f, lum)); return; }
        var m = (a + b) * 0.5f; var d = b - a;
        m += new Vector2(-d.Y, d.X) * (rn.F() - 0.5f) * disp;
        float wm = (w0 + w1) * 0.5f;
        Fractal(segs, rn, a, m, disp * 0.55f, depth - 1, w0, wm, lum, branches);
        Fractal(segs, rn, m, b, disp * 0.55f, depth - 1, wm, w1, lum, branches);
        if (branches > 0 && depth >= 3 && rn.F() < 0.35f)
        {
            float ang = (rn.F() - 0.5f) * 1.4f;
            var dir = new Vector2(d.X * MathF.Cos(ang) - d.Y * MathF.Sin(ang), d.X * MathF.Sin(ang) + d.Y * MathF.Cos(ang)) * (0.35f + 0.3f * rn.F());
            Fractal(segs, rn, m, m + dir, disp * 0.6f, depth - 2, wm * 0.6f, wm * 0.15f, lum * 0.7f, branches - 1);
        }
    }

    /// <summary>(núcleo nítido, brilho) dos segmentos no ponto P.</summary>
    internal static (float core, float glow) SegLight(List<(Vector2 a, Vector2 b, float w, float lum)> segs, Vector2 P, float pxw, float glowR)
    {
        float core = 0f, glow = 0f;
        foreach (var (a, b, w, lum) in segs)
        {
            var ab = b - a; float l2 = ab.LengthSquared(); if (l2 < 1e-10f) continue;
            float tt = Math.Clamp(Vector2.Dot(P - a, ab) / l2, 0f, 1f);
            float d = (P - (a + ab * tt)).Length();
            if (d > glowR * 6f) continue;
            float cw = MathF.Max(w, pxw * 0.7f);
            core = MathF.Max(core, Math.Clamp(1f - (d - cw * 0.5f) / (pxw * 0.9f), 0f, 1f) * lum);
            glow = MathF.Max(glow, MathF.Exp(-d / (glowR + w * 1.5f)) * lum);
        }
        return (core, glow);
    }

    static readonly Vector2[] CrystalPoly = { new(0f, 0.52f), new(0.15f, 0.20f), new(0.13f, -0.24f), new(0f, -0.52f), new(-0.13f, -0.24f), new(-0.15f, 0.20f) };

    /// <summary>Joia da Tempestade. style 6: pulsar/quasar (núcleo ofuscante, disco de acreção e dois jatos);
    /// style 3: núcleo de plasma (usado nas estrelas binárias da Lendária).</summary>
    internal static float[] StormGem(int n, int frame, int frames, int style)
    {
        float phase = frame / (float)frames, pa = phase * MathF.Tau;
        var px = new float[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var P = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                float r = P.Length();
                var acc = Vector3.Zero; float al = 0f;
                void Over(Vector3 c, float a) { a = Math.Clamp(a, 0f, 1f); acc = acc * (1f - a) + c * a; al = al * (1f - a) + a; }
                var white = new Vector3(0.97f, 0.99f, 1f); var cyan = new Vector3(0.40f, 0.75f, 1f); var blue = new Vector3(0.18f, 0.45f, 1f);
                switch (style)
                {
                    case 3:
                    {
                        // Núcleo de plasma: coração branco-quente, coroa de labaredas elétricas escorrendo para fora
                        // (crossfade de fase: loop sem emenda) e estrela de lente longa que dá o destaque.
                        float an = MathF.Atan2(P.Y, P.X);
                        float Fl(float sh) => Fbm3(new Vector3(MathF.Cos(an) * 2.6f, MathF.Sin(an) * 2.6f, r * 6f - sh * 3f));
                        float fl = Fl(phase) + (Fl(phase - 1f) - Fl(phase)) * phase;
                        float rays = MathF.Pow(Math.Clamp(fl * 1.5f - 0.35f, 0f, 1f), 1.6f);
                        float corona = MathF.Exp(-MathF.Max(r - 0.16f, 0f) / (0.03f + 0.26f * rays)) * (0.35f + 0.65f * rays);   // labaredas bem marcadas
                        float throb = 0.9f + 0.1f * MathF.Sin(pa * 2f);
                        Over(blue, MathF.Exp(-r / 0.28f) * 0.45f * throb);   // halo curto: não lava a esfera
                        Over(cyan, corona * throb);
                        Over(new Vector3(0.75f, 0.92f, 1f), MathF.Exp(-Sq(r / 0.22f)) * throb);
                        Over(white, Math.Clamp((0.17f * throb - r) / 0.035f, 0f, 1f));
                        // estrela de lente: traço horizontal longo e vertical curto, finos, girando devagar
                        float rot = pa * 0.25f;
                        float qx = P.X * MathF.Cos(rot) + P.Y * MathF.Sin(rot), qy = -P.X * MathF.Sin(rot) + P.Y * MathF.Cos(rot);
                        float st = MathF.Exp(-MathF.Abs(qy) / 0.012f) * MathF.Exp(-MathF.Abs(qx) / 0.75f) * 0.9f
                                 + MathF.Exp(-MathF.Abs(qx) / 0.012f) * MathF.Exp(-MathF.Abs(qy) / 0.40f) * 0.7f;
                        Over(white, st * throb);
                        break;
                    }
                    case 6:
                    {
                        // Pulsar/quasar: núcleo minúsculo e ofuscante, disco de acreção fino e inclinado girando,
                        // e dois jatos opostos que precessionam devagar (fecha o loop).
                        float throb = 0.9f + 0.1f * MathF.Sin(pa * 4f);
                        // jatos
                        float ja = MathF.PI * 0.5f + 0.35f + 0.22f * MathF.Sin(pa);   // eixo quase vertical, oscilando
                        var ax = new Vector2(MathF.Cos(ja), MathF.Sin(ja));
                        float along = Vector2.Dot(P, ax), perp = MathF.Abs(P.X * ax.Y - P.Y * ax.X);
                        float La = MathF.Abs(along);
                        float Kn(float sh) => Fbm3(new Vector3(La * 7f - sh * 4f, along > 0 ? 1.3f : 7.1f, 2f));
                        float knots = Kn(phase) + (Kn(phase - 1f) - Kn(phase)) * phase;
                        float width = 0.014f + 0.06f * La;
                        float jet = MathF.Exp(-Sq(perp / width)) * MathF.Exp(-La / 0.9f) * (0.8f + 1.2f * knots) * Math.Clamp(La / 0.06f, 0f, 1f);
                        float jetCore = MathF.Exp(-Sq(perp / (width * 0.35f))) * MathF.Exp(-La / 0.6f) * 1.2f;
                        // disco (plano inclinado, perpendicular ao jato)
                        var dax = new Vector2(ax.Y, -ax.X);   // eixo maior do disco
                        float du = Vector2.Dot(P, dax), dv = Vector2.Dot(P, ax) / 0.26f;
                        float dr = MathF.Sqrt(du * du + dv * dv), dth = MathF.Atan2(dv, du);
                        float disk = 0f;
                        if (dr > 0.14f && dr < 0.46f)
                        {
                            float Dk(float sh) => Fbm3(new Vector3(MathF.Cos(dth - sh * MathF.Tau) * 3f, MathF.Sin(dth - sh * MathF.Tau) * 3f, dr * 14f));
                            float dn = Dk(phase);   // gira em bloco 1 volta por loop (sem emenda)
                            float band = MathF.Sin((dr - 0.14f) / 0.32f * MathF.PI);
                            disk = band * (0.6f + 1.2f * dn) * (1f + 0.5f * MathF.Cos(dth));   // lado que vem para nós brilha mais
                        }
                        bool front = dv < 0f;
                        Over(blue, MathF.Exp(-r / 0.30f) * 0.6f * throb);
                        Over(blue, MathF.Exp(-Sq(perp / (width * 3f))) * MathF.Exp(-La / 0.9f) * 0.5f);   // halo dos jatos
                        Over(cyan, jet * throb);
                        Over(white, jetCore * 0.9f);
                        if (!front) Over(Vector3.Lerp(cyan, white, Math.Clamp(disk - 0.4f, 0f, 1f)), Math.Clamp(disk, 0f, 1f) * 0.9f);
                        Over(cyan, MathF.Exp(-Sq(r / 0.18f)) * throb);
                        Over(new Vector3(0.8f, 0.94f, 1f), MathF.Exp(-Sq(r / 0.11f)) * throb);
                        Over(white, Math.Clamp((0.085f * throb - r) / 0.02f, 0f, 1f));
                        // brilho de lente horizontal, fino (o núcleo ofusca)
                        Over(white, MathF.Exp(-MathF.Abs(P.Y) / 0.008f) * MathF.Exp(-MathF.Abs(P.X) / 0.5f) * 0.7f * throb);
                        if (front) Over(Vector3.Lerp(cyan, white, Math.Clamp(disk - 0.4f, 0f, 1f)), Math.Clamp(disk, 0f, 1f) * 0.9f);
                        break;
                    }
                }
                float fade = style == 6 ? MathF.Pow(Math.Clamp((0.99f - r) / 0.45f, 0f, 1f), 1.5f) : Math.Clamp((0.99f - r) / 0.06f, 0f, 1f);   // pulsar: some devagar (sem borda de disco)
                al *= fade;
                if (al < 0.003f) continue;
                int o = (y * n + x) * 4;
                px[o] = Math.Min(1f, acc.X / Math.Max(al / fade, 1e-4f)); px[o + 1] = Math.Min(1f, acc.Y / Math.Max(al / fade, 1e-4f)); px[o + 2] = Math.Min(1f, acc.Z / Math.Max(al / fade, 1e-4f)); px[o + 3] = al;
            }
        return px;
    }

    /// <summary>Relâmpago em alta qualidade para esticar entre dois pontos (vertical na textura): fractal com galhos,
    /// núcleo branco nítido e brilho ciano macio. Substitui o raio antigo em tudo da Tempestade.</summary>
    internal static float[] HqLightning(int n, int seed)
    {
        var rn = new Rng(seed * 7919 + 3);
        var segs = new List<(Vector2 a, Vector2 b, float w, float lum)>();
        Fractal(segs, rn, new Vector2(0f, -0.96f), new Vector2(0f, 0.96f), 0.55f, 7, 0.045f, 0.045f, 1f, 2);
        var px = new float[n * n * 4];
        float pxw = 2f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var P = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                if (MathF.Abs(P.X) > 0.98f) continue;
                var (c, g) = SegLight(segs, P, pxw, 0.06f);
                float edge = Math.Clamp((0.98f - MathF.Abs(P.X)) / 0.15f, 0f, 1f) * Math.Clamp((0.99f - MathF.Abs(P.Y)) / 0.04f, 0f, 1f);
                float I = MathF.Max(c, g * 0.55f) * edge;
                if (I < 0.004f) continue;
                var col = Vector3.Lerp(new Vector3(0.30f, 0.62f, 1f), new Vector3(0.97f, 0.99f, 1f), Math.Clamp(c * 1.2f, 0f, 1f));
                int o = (y * n + x) * 4;
                px[o] = col.X; px[o + 1] = col.Y; px[o + 2] = col.Z; px[o + 3] = Math.Clamp(I, 0f, 1f);
            }
        return px;
    }

    /// <summary>Feixe de energia em queda (vertical na textura): a cabeça (y = +1) é branca e larga, o rastro afina
    /// e esmaece até sumir em y = -1, com fiapos elétricos finos correndo ao lado.</summary>
    internal static float[] KillBeam(int n)
    {
        var rn = new Rng(77);
        var segs = new List<(Vector2 a, Vector2 b, float w, float lum)>();
        for (int k = 0; k < 2; k++) Fractal(segs, rn, new Vector2(0f, -0.9f), new Vector2(0f, 0.85f), 0.25f, 6, 0.006f, 0.012f, 0.55f, 1);
        var px = new float[n * n * 4];
        float pxw = 2f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var P = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                float tt = Math.Clamp((P.Y + 1f) * 0.5f, 0f, 1f);   // 0 cauda .. 1 cabeça
                float cw = 0.015f + 0.11f * MathF.Pow(tt, 1.6f);
                float core = MathF.Exp(-Sq(P.X / cw)) * MathF.Pow(tt, 0.9f);
                float glow = MathF.Exp(-MathF.Abs(P.X) / (0.05f + 0.25f * tt)) * 0.65f * MathF.Pow(tt, 1.2f);
                var (c, _) = SegLight(segs, P, pxw, 0.02f);
                float head = MathF.Exp(-((P.Y - 0.86f) * (P.Y - 0.86f) + P.X * P.X) / 0.012f);   // bola na ponta
                float I = MathF.Max(MathF.Max(core, glow), MathF.Max(c * tt, head)) * Math.Clamp((0.99f - P.Y) / 0.04f, 0f, 1f) * Math.Clamp((0.98f - MathF.Abs(P.X)) / 0.1f, 0f, 1f);
                if (I < 0.004f) continue;
                var col = Vector3.Lerp(new Vector3(0.30f, 0.62f, 1f), new Vector3(0.97f, 0.99f, 1f), Math.Clamp(MathF.Max(core, head) * 1.2f, 0f, 1f));
                int o = (y * n + x) * 4;
                px[o] = col.X; px[o + 1] = col.Y; px[o + 2] = col.Z; px[o + 3] = Math.Clamp(I, 0f, 1f);
            }
        return px;
    }

    /// <summary>Onda de choque da Tempestade: anel fino e limpo com arcos curtos estalando colados nele.</summary>
    internal static float[] StormShock(int n, int seed)
    {
        var rn = new Rng(seed * 4099 + 11);
        var segs = new List<(Vector2 a, Vector2 b, float w, float lum)>();
        for (int k = 0; k < 7; k++)
        {
            float a0 = rn.F() * MathF.Tau, span = 0.35f + 0.4f * rn.F();
            var p0 = new Vector2(MathF.Cos(a0), MathF.Sin(a0)) * 0.80f;
            var p1 = new Vector2(MathF.Cos(a0 + span), MathF.Sin(a0 + span)) * 0.80f;
            Fractal(segs, rn, p0, p1, 0.35f, 5, 0.010f, 0.010f, 0.9f, 1);
        }
        var px = new float[n * n * 4];
        float pxw = 2f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var P = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                float r = P.Length();
                float ring = MathF.Exp(-Sq((r - 0.80f) / 0.012f)) + MathF.Exp(-Sq((r - 0.80f) / 0.05f)) * 0.45f;
                var (c, g) = SegLight(segs, P, pxw, 0.03f);
                float I = MathF.Max(MathF.Max(ring, c), g * 0.6f) * Math.Clamp((0.99f - r) / 0.05f, 0f, 1f);
                if (I < 0.004f) continue;
                var col = Vector3.Lerp(new Vector3(0.35f, 0.68f, 1f), new Vector3(0.97f, 0.99f, 1f), Math.Clamp(MathF.Max(c, ring - 0.4f), 0f, 1f));
                int o = (y * n + x) * 4;
                px[o] = col.X; px[o + 1] = col.Y; px[o + 2] = col.Z; px[o + 3] = Math.Clamp(I, 0f, 1f);
            }
        return px;
    }

    /// <summary>Arcos elétricos do anel, em alta qualidade: raios fractais (subdivisão do ponto médio), finos e
    /// afinando nas pontas, com galhos; núcleo branco nítido e brilho ciano suave em volta. Cada quadro tem raios
    /// novos (sorteados pelo índice); os quadros são trocados sem mistura, como relâmpago de verdade.</summary>
    internal static float[] StormCore(int n, int frame)
    {
        var segs = new List<(Vector2 a, Vector2 b, float w, float lum)>();
        int seed = frame * 7919;
        float Rnd() { seed = unchecked(seed * 1103515245 + 12345); return ((seed >> 8) & 0xFFFF) / 65535f; }
        void Fractal(Vector2 a, Vector2 b, float disp, int depth, float w0, float w1, float lum, int branches)
        {
            if (depth == 0) { segs.Add((a, b, (w0 + w1) * 0.5f, lum)); return; }
            var m = (a + b) * 0.5f;
            var d = b - a; var nrm = new Vector2(-d.Y, d.X);
            m += nrm * (Rnd() - 0.5f) * disp;
            float wm = (w0 + w1) * 0.5f;
            Fractal(a, m, disp * 0.55f, depth - 1, w0, wm, lum, branches);
            Fractal(m, b, disp * 0.55f, depth - 1, wm, w1, lum, branches);
            if (branches > 0 && depth >= 3 && Rnd() < 0.35f)
            {
                // galho: sai do meio, mais fino e mais apagado
                float ang = (Rnd() - 0.5f) * 1.4f;
                var dir = new Vector2(d.X * MathF.Cos(ang) - d.Y * MathF.Sin(ang), d.X * MathF.Sin(ang) + d.Y * MathF.Cos(ang)) * (0.35f + 0.3f * Rnd());
                Fractal(m, m + dir, disp * 0.6f, depth - 2, wm * 0.6f, wm * 0.15f, lum * 0.7f, branches - 1);
            }
        }
        float R = StormRing;
        int nOut = 2 + (int)(Rnd() * 2f);
        for (int k = 0; k < nOut; k++)
        {
            float a = Rnd() * MathF.Tau;
            var st = new Vector2(MathF.Cos(a), MathF.Sin(a)) * R;
            float len = 0.18f + 0.22f * Rnd();
            float ta = a + (Rnd() - 0.5f) * 0.7f;
            var en = st + new Vector2(MathF.Cos(ta), MathF.Sin(ta)) * len;
            if (en.Length() > 0.95f) en = Vector2.Normalize(en) * 0.95f;
            Fractal(st, en, 0.38f, 7, 0.011f, 0.002f, 1f, 2);
        }
        int nArc = 1 + (int)(Rnd() * 2.5f);
        for (int k = 0; k < nArc; k++)
        {
            // arco que sai do anel e volta nele: duas metades fractais passando por um ponto para fora
            float a0 = Rnd() * MathF.Tau, span = 0.5f + 0.6f * Rnd();
            float am = a0 + span * 0.5f, bulge = R + 0.07f + 0.09f * Rnd();
            var p0 = new Vector2(MathF.Cos(a0), MathF.Sin(a0)) * R;
            var p1 = new Vector2(MathF.Cos(am), MathF.Sin(am)) * bulge;
            var p2 = new Vector2(MathF.Cos(a0 + span), MathF.Sin(a0 + span)) * R;
            Fractal(p0, p1, 0.30f, 6, 0.006f, 0.008f, 0.9f, 1);
            Fractal(p1, p2, 0.30f, 6, 0.008f, 0.006f, 0.9f, 1);
        }
        var px = new float[n * n * 4];
        float pxw = 2f / n;   // tamanho de um pixel: o núcleo nunca fica mais fino que ~1 px (sem serrilhado)
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var P = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                float core = 0f, glow = 0f;
                foreach (var (a, b, w, lum) in segs)
                {
                    var ab = b - a; float l2 = ab.LengthSquared(); if (l2 < 1e-10f) continue;
                    float tt = Math.Clamp(Vector2.Dot(P - a, ab) / l2, 0f, 1f);
                    float d = (P - (a + ab * tt)).Length();
                    if (d > 0.09f) continue;
                    float cw = MathF.Max(w, pxw * 0.7f);
                    core = MathF.Max(core, Math.Clamp(1f - (d - cw * 0.5f) / (pxw * 0.9f), 0f, 1f) * lum);   // linha nítida, borda antisserrilhada
                    glow = MathF.Max(glow, MathF.Exp(-d / (0.010f + w * 1.5f)) * 0.42f * lum);   // halo macio que cai rápido (somar virava um tubo chapado)                                // brilho somado (onde cruza, acende mais)
                }
                float r = P.Length();
                float fade = Math.Clamp((0.99f - r) / 0.05f, 0f, 1f);
                float I = MathF.Max(core, glow) * fade;
                if (I < 0.004f) continue;
                var c = Vector3.Lerp(new Vector3(0.30f, 0.62f, 1f), new Vector3(0.97f, 0.99f, 1f), Math.Clamp(core * 1.2f, 0f, 1f));
                int o = (y * n + x) * 4;
                px[o] = c.X; px[o + 1] = c.Y; px[o + 2] = c.Z; px[o + 3] = Math.Clamp(I, 0f, 1f);
            }
        return px;
    }

    /// <summary>Singularidade do Caos: núcleo negro com anel de fótons, disco de energia roxa girando em volta
    /// (a parte de trás aparece curvada por cima do buraco) e fiapos caindo em espiral. phase 0..1 fecha o loop.</summary>
    internal static float[] VoidOrb(int n, float radius, float phase)
    {
        var px = new float[n * n * 4];
        float R = radius, rh = R * 0.30f, tilt = 0.40f;
        float pa = phase * MathF.Tau;
        Vector3 DiskCol(float rd, float th)
        {
            // rd: 0 borda interna .. 1 borda externa
            var hot = new Vector3(1f, 0.85f, 1f); var mag = new Vector3(0.85f, 0.25f, 0.95f); var deep = new Vector3(0.28f, 0.05f, 0.50f);
            var c = rd < 0.3f ? Vector3.Lerp(hot, mag, rd / 0.3f) : Vector3.Lerp(mag, deep, (rd - 0.3f) / 0.7f);
            return c * (1f + 0.45f * MathF.Cos(th));   // o lado que vem na nossa direção brilha mais
        }
        float DiskDen(float rad, float th)
        {
            // espiral girando em bloco (1 volta por loop) + fervura em crossfade
            float sw = th + 3.2f * MathF.Log(MathF.Max(rad, 0.05f)) - pa;
            var b = new Vector3(MathF.Cos(sw) * 2.2f, MathF.Sin(sw) * 2.2f, rad * 6f);
            float f0 = Fbm3(b + new Vector3(0, 0, phase * 1.5f)), f1 = Fbm3(b + new Vector3(0, 0, (phase - 1f) * 1.5f));
            return f0 + (f1 - f0) * phase;
        }
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float r = MathF.Sqrt(u * u + v * v);
                var acc = Vector3.Zero; float al = 0f;
                void Over(Vector3 c, float a) { acc = acc * (1f - a) + c * a; al = al * (1f - a) + a; }
                // Disco (plano inclinado): coordenadas no plano.
                float du = u, dv = v / tilt, drad = MathF.Sqrt(du * du + dv * dv), dth = MathF.Atan2(dv, du);
                float rin = rh * 1.25f, rout = R * 0.98f;
                float diskA = 0f; Vector3 diskC = Vector3.Zero;
                if (drad > rin && drad < rout)
                {
                    float rd = (drad - rin) / (rout - rin);
                    float den = DiskDen(drad / R, dth);
                    diskA = Math.Clamp((0.35f + 1.3f * den) * (1f - rd) * MathF.Min(1f, rd * 8f) * 1.3f, 0f, 1f);
                    diskC = DiskCol(rd, dth) * (0.6f + 0.8f * den);
                }
                bool front = v > 0f;   // metade de baixo do disco passa na frente do buraco
                // Parte de trás do disco, vista curvada por cima do buraco (lente).
                if (v < 0f && r > rh * 0.95f && r < rh * 2.1f)
                {
                    float q = (r - rh) / (rh * 1.1f);
                    float th = MathF.Atan2(v, u);
                    float den = DiskDen(0.4f + q * 0.5f, th * 1.0f + 1.3f);
                    float la = Math.Clamp((1f - MathF.Abs(q - 0.35f) / 0.65f), 0f, 1f) * (0.5f + 0.8f * den) * MathF.Min(1f, -v / (rh * 0.8f));
                    Over(DiskCol(Math.Clamp(q, 0f, 1f), th) * (0.6f + 0.7f * den), Math.Clamp(la, 0f, 1f) * 0.85f);
                }
                if (!front && diskA > 0f) Over(diskC, diskA);
                // Buraco negro + anel de fótons.
                if (r < rh) Over(new Vector3(0.01f, 0f, 0.02f), Math.Clamp((rh - r) / (rh * 0.06f), 0f, 1f));
                float ring = MathF.Exp(-Sq((r - rh * 1.04f) / (rh * 0.05f)));
                Over(new Vector3(1f, 0.88f, 1f), ring * (0.75f + 0.25f * MathF.Sin(pa * 2f + MathF.Atan2(v, u) * 2f)));
                if (front && diskA > 0f && (r > rh * 0.98f || true)) Over(diskC, diskA);
                // Fiapos de energia espiralando para dentro, fora do disco.
                if (r > R * 0.55f && r < 0.97f)
                {
                    float th = MathF.Atan2(v, u);
                    float arm = MathF.Sin(th * 3f + 5f * MathF.Log(r) + pa * 3f);
                    float wisp = MathF.Pow(Math.Max(0f, arm), 12f) * Math.Clamp((0.97f - r) / 0.25f, 0f, 1f) * Math.Clamp((r - R * 0.55f) / (R * 0.15f), 0f, 1f) * 0.45f;
                    if (wisp > 0.003f) Over(new Vector3(0.75f, 0.35f, 1f), wisp);
                }
                // Halo roxo fraco.
                float halo = MathF.Exp(-Sq(r / (R * 0.75f))) * 0.18f;
                if (al < 0.999f) Over(new Vector3(0.55f, 0.15f, 0.9f), halo * (1f - al));
                if (al < 0.003f) continue;
                int o = (y * n + x) * 4;
                px[o] = Math.Min(1f, acc.X / al); px[o + 1] = Math.Min(1f, acc.Y / al); px[o + 2] = Math.Min(1f, acc.Z / al); px[o + 3] = Math.Clamp(al, 0f, 1f);
            }
        return px;
    }

    /// <summary>Pedaço da fita do abate do Caos (cápsula horizontal): miolo branco-rosado, borda magenta, brilho roxo.</summary>
    internal static float[] ChaosRibbon(int n, bool light = false)
    {
        var px = new float[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float d = MathF.Sqrt(Sq(MathF.Max(MathF.Abs(u) - 0.55f, 0f) / 0.45f) + Sq(v));   // cápsula
                float core = MathF.Exp(-Sq(d / 0.22f)), glow = MathF.Exp(-d / 0.30f) * 0.7f;
                float I = MathF.Max(core, glow) * Math.Clamp((1f - d) / 0.15f, 0f, 1f);
                if (I < 0.004f) continue;
                var c = light ? Vector3.Lerp(new Vector3(0.75f, 0.95f, 0.45f), new Vector3(1f, 1f, 0.92f), Math.Clamp(core * 1.3f, 0f, 1f))   // luz: lima-pálido → branco
                              : Vector3.Lerp(new Vector3(0.55f, 0.12f, 0.85f), new Vector3(1f, 0.85f, 1f), Math.Clamp(core * 1.3f, 0f, 1f));
                int o = (y * n + x) * 4;
                px[o] = c.X; px[o + 1] = c.Y; px[o + 2] = c.Z; px[o + 3] = Math.Clamp(I, 0f, 1f);
            }
        return px;
    }

    /// <summary>Anel de luz do buraco branco: fino e brilhante, com brilho macio dos dois lados (sem banda escura).</summary>
    internal static float[] LightRing(int n)
    {
        var px = new float[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, r = MathF.Sqrt(u * u + v * v);
                float I = MathF.Exp(-Sq((r - 0.80f) / 0.02f)) + MathF.Exp(-Sq((r - 0.80f) / 0.09f)) * 0.45f;
                I *= Math.Clamp((0.99f - r) / 0.06f, 0f, 1f);
                if (I < 0.004f) continue;
                var c = Vector3.Lerp(new Vector3(0.85f, 1f, 0.6f), new Vector3(1f, 1f, 0.95f), Math.Clamp(I, 0f, 1f));
                int o = (y * n + x) * 4;
                px[o] = c.X; px[o + 1] = c.Y; px[o + 2] = c.Z; px[o + 3] = Math.Clamp(I, 0f, 1f);
            }
        return px;
    }

    /// <summary>Onda de distorção do Caos: anel fino roxo-claro com borda interna escura (lente gravitacional).</summary>
    internal static float[] ChaosLens(int n)
    {
        var px = new float[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, r = MathF.Sqrt(u * u + v * v);
                float bright = MathF.Exp(-Sq((r - 0.82f) / 0.025f)) + MathF.Exp(-Sq((r - 0.82f) / 0.08f)) * 0.35f;
                float dark = MathF.Exp(-Sq((r - 0.72f) / 0.06f)) * 0.45f;
                int o = (y * n + x) * 4;
                if (bright >= dark && bright > 0.004f) { px[o] = 0.92f; px[o + 1] = 0.70f; px[o + 2] = 1f; px[o + 3] = Math.Clamp(bright, 0f, 1f); }
                else if (dark > 0.004f) { px[o] = 0.04f; px[o + 1] = 0f; px[o + 2] = 0.08f; px[o + 3] = dark; }
            }
        return px;
    }

    /// <summary>Buraco branco (o oposto do buraco negro): centro ofuscante que expele luz; disco inclinado com
    /// braços em espiral saindo para fora; jorros de luz escorrendo radialmente; anel claro em volta do centro e
    /// a parte de trás do disco curvada por cima. Cores da paleta da Luz. phase 0..1 fecha o loop.</summary>
    internal static float[] WhiteHole(int n, float radius, float phase)
    {
        var px = new float[n * n * 4];
        float pa = phase * MathF.Tau;
        float R = radius, rh = R * 0.22f * (1f + 0.05f * MathF.Sin(pa * 2f)), tilt = 0.40f;   // o centro respira
        // Erupção: uma vez por volta o centro cospe dois jatos curtos pelos polos (sobe rápido, some devagar).
        float er = phase < 0.12f ? phase / 0.12f : MathF.Max(0f, 1f - (phase - 0.12f) / 0.45f);
        er = er * er;
        // Faíscas de luz expelidas: saem do centro seguindo a espiral do disco e apagam na borda.
        var motes = new (float x, float y, float a)[10];
        for (int k = 0; k < 10; k++)
        {
            float life = phase + Hash1(k + 900); life -= MathF.Floor(life);
            float mr = rh * 1.3f + life * (R * 0.95f - rh * 1.3f);
            float mth = Hash1(k + 950) * MathF.Tau - 3.2f * MathF.Log(MathF.Max(mr / R, 0.05f)) + pa;
            motes[k] = (MathF.Cos(mth) * mr, MathF.Sin(mth) * mr * tilt, MathF.Sin(life * MathF.PI));
        }
        var white = new Vector3(1f, 1f, 0.96f); var pale = new Vector3(0.97f, 1f, 0.70f); var lime = new Vector3(0.70f, 0.95f, 0.45f); var teal = new Vector3(0.30f, 0.80f, 0.65f);
        Vector3 DiskCol(float rd, float th)
        {
            var c = rd < 0.25f ? Vector3.Lerp(white, pale, rd / 0.25f) : rd < 0.6f ? Vector3.Lerp(pale, lime, (rd - 0.25f) / 0.35f) : Vector3.Lerp(lime, teal, (rd - 0.6f) / 0.4f);
            return c * (1f + 0.30f * MathF.Cos(th));
        }
        float DiskDen(float rad, float th)
        {
            // espiral saindo para fora (sinal trocado do buraco negro) + fervura em crossfade
            float sw = th - 3.2f * MathF.Log(MathF.Max(rad, 0.05f)) + pa;
            var b = new Vector3(MathF.Cos(sw) * 2.2f, MathF.Sin(sw) * 2.2f, rad * 6f);
            float f0 = Fbm3(b + new Vector3(0, 0, phase * 1.5f)), f1 = Fbm3(b + new Vector3(0, 0, (phase - 1f) * 1.5f));
            return f0 + (f1 - f0) * phase;
        }
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float r = MathF.Sqrt(u * u + v * v), an = MathF.Atan2(v, u);
                var acc = Vector3.Zero; float al = 0f;
                void Over(Vector3 c, float a) { a = Math.Clamp(a, 0f, 1f); acc = acc * (1f - a) + c * a; al = al * (1f - a) + a; }
                // jorros de luz escorrendo para fora (radiais), fracos, por trás de tudo
                float J(float sh) => Fbm3(new Vector3(MathF.Cos(an) * 4f, MathF.Sin(an) * 4f, r * 3f - sh * 2.5f));
                float jet = J(phase) + (J(phase - 1f) - J(phase)) * phase;
                float rays = MathF.Pow(Math.Clamp(jet * 1.6f - 0.55f, 0f, 1f), 1.5f) * Math.Clamp((0.98f - r) / 0.3f, 0f, 1f) * Math.Clamp((r - rh) / (rh * 2f), 0f, 1f);
                Over(pale, rays * 0.55f);
                Over(lime, MathF.Exp(-Sq(r / (R * 0.70f))) * 0.12f);
                // disco
                float du = u, dv = v / tilt, drad = MathF.Sqrt(du * du + dv * dv), dth = MathF.Atan2(dv, du);
                float rin = rh * 1.3f, rout = R * 0.98f;
                float diskA = 0f; Vector3 diskC = Vector3.Zero;
                if (drad > rin && drad < rout)
                {
                    float rd = (drad - rin) / (rout - rin);
                    float den = DiskDen(drad / R, dth);
                    float arm = Math.Clamp((den - 0.42f) * 3.2f, 0f, 1f);   // braços da espiral bem marcados
                    diskA = Math.Clamp((0.15f + 1.1f * arm) * (1f - rd) * MathF.Min(1f, rd * 8f) * 1.3f, 0f, 1f);
                    diskC = DiskCol(rd, dth) * (0.8f + 0.4f * arm);
                }
                if (v < 0f && r > rh * 0.95f && r < rh * 2.3f)
                {
                    float q = (r - rh) / (rh * 1.3f);
                    float den = DiskDen(0.4f + q * 0.5f, an + 1.3f);
                    float la = Math.Clamp(1f - MathF.Abs(q - 0.35f) / 0.65f, 0f, 1f) * (0.5f + 0.8f * den) * MathF.Min(1f, -v / (rh * 0.8f));
                    Over(DiskCol(Math.Clamp(q, 0f, 1f), an) * (0.75f + 0.5f * den), la * 0.85f);
                }
                if (diskA > 0f) Over(diskC, diskA);   // disco inteiro antes do centro: a luz emitida fica por cima (sem corte no meio)
                // centro ofuscante (o "horizonte" que só expele) com bloom e anel claro
                Over(pale, MathF.Exp(-Sq(r / (rh * 2.2f))) * 0.9f);
                Over(white, Math.Clamp((rh - r) / (rh * 0.08f), 0f, 1f));
                float ring = MathF.Exp(-Sq((r - rh * 1.06f) / (rh * 0.06f)));
                Over(white, ring * (0.8f + 0.2f * MathF.Sin(pa * 2f + an * 2f)));
                // a luz do centro passa por cima da frente do disco (ela é emitida, não engolida): sem corte reto
                Over(white, MathF.Exp(-Sq(r / (rh * 1.15f))) * 0.85f);
                // jatos da erupção (eixo quase vertical, finos, esmaecendo com a distância)
                if (er > 0.01f)
                {
                    float jx = u * 0.97f - v * 0.24f, jy = u * 0.24f + v * 0.97f;   // gira ~14°
                    float La = MathF.Abs(jy), wj = 0.012f + 0.05f * La;
                    float reach = 0.25f + 0.70f * MathF.Sqrt(er);
                    float ej = MathF.Exp(-Sq(jx / wj)) * Math.Clamp((reach - La) / 0.15f, 0f, 1f) * Math.Clamp((La - rh * 0.6f) / rh, 0f, 1f) * er;
                    Over(pale, MathF.Exp(-Sq(jx / (wj * 3f))) * Math.Clamp((reach - La) / 0.2f, 0f, 1f) * er * 0.4f);
                    Over(white, ej);
                }
                // faíscas expelidas
                foreach (var (mx, my, ma) in motes)
                {
                    float d2 = (u - mx) * (u - mx) + (v - my) * (v - my);
                    if (d2 < 0.004f) Over(white, MathF.Exp(-d2 / 0.00025f) * ma * 0.9f);
                }
                // nada encosta na borda da textura (senão aparece um quadrado em volta)
                float edgeF = Math.Clamp((1f - r) / 0.18f, 0f, 1f) * Math.Clamp((0.98f - MathF.Max(MathF.Abs(u), MathF.Abs(v))) / 0.08f, 0f, 1f);
                if (al < 0.003f || edgeF <= 0f) continue;
                int o = (y * n + x) * 4;
                px[o] = Math.Min(1f, acc.X / al); px[o + 1] = Math.Min(1f, acc.Y / al); px[o + 2] = Math.Min(1f, acc.Z / al); px[o + 3] = al * edgeF;
            }
        return px;
    }

    static float Hash1(int k) { uint h = (uint)k * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; return (h & 0xFFFFFF) / 16777216f; }

    /// <summary>
    /// Ilumina uma textura redonda como esfera 3D (normal exata da esfera): luz principal, brilho
    /// especular, reflexo de borda (fresnel) e contraluz. A pintura vira o "albedo".
    /// </summary>
    internal static void SphereShade(float[] px, int n, float radius, Vector3 rimCol)
    {
        var L = Vector3.Normalize(new Vector3(-0.45f, 0.65f, 0.62f));
        var H = Vector3.Normalize(L + Vector3.UnitZ);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int o = (y * n + x) * 4;
                if (px[o + 3] <= 0.001f) continue;
                float u = ((x + 0.5f) / n * 2f - 1f) / radius, v = ((y + 0.5f) / n * 2f - 1f) / radius;
                float q = u * u + v * v;
                if (q >= 1f) continue;
                var N = new Vector3(u, v, MathF.Sqrt(1f - q));
                float ndl = MathF.Max(0f, Vector3.Dot(N, L));
                float spec = MathF.Pow(MathF.Max(0f, Vector3.Dot(N, H)), 60f) * 0.9f;
                float fres = MathF.Pow(1f - N.Z, 3f);
                float back = MathF.Max(0f, -N.X * 0.4f - N.Y * 0.7f + 0.2f) * fres;
                float diff = 0.30f + 0.85f * ndl;
                for (int k = 0; k < 3; k++)
                {
                    float rc = k == 0 ? rimCol.X : k == 1 ? rimCol.Y : rimCol.Z;
                    px[o + k] = Math.Clamp(px[o + k] * diff + spec + fres * 0.25f + back * rc * 0.9f, 0f, 1f);
                }
            }
    }

    static Vector3 Hue(float h)
    {
        float r = Math.Clamp(MathF.Abs(h * 6f - 3f) - 1f, 0f, 1f), g = Math.Clamp(2f - MathF.Abs(h * 6f - 2f), 0f, 1f), b = Math.Clamp(2f - MathF.Abs(h * 6f - 4f), 0f, 1f);
        return new Vector3(r, g, b);
    }

    /// <summary>Recua o contorno (polígono anti-horário) por uma distância, pelo bissetor de cada vértice.</summary>
    static Vector2[] Inset(Vector2[] p, float d)
    {
        int n = p.Length; var r = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            var a = p[(i + n - 1) % n]; var b = p[i]; var c = p[(i + 1) % n];
            var e1 = Vector2.Normalize(b - a); var e2 = Vector2.Normalize(c - b);
            var n1 = new Vector2(-e1.Y, e1.X); var n2 = new Vector2(-e2.Y, e2.X);   // normais para dentro (anti-horário)
            var bis = n1 + n2; float bl = bis.Length();
            if (bl < 1e-4f) { r[i] = b + n1 * d; continue; }
            bis /= bl;
            float cos = Vector2.Dot(bis, n1);
            r[i] = b + bis * (d / MathF.Max(cos, 0.35f));
        }
        return r;
    }

    internal static Mesh Cut(Vector2[] girdle, float table = 0.16f, float crown = 0.26f, float depth = 0.70f, bool convex = false)
    {
        var m = new Mesh();
        int n = girdle.Length;
        var c = Vector2.Zero; foreach (var q in girdle) c += q; c /= n;
        // Formas convexas: mesa e facetas-estrela pela escala em direção ao centro (sem dobras nas pontas).
        Vector2[] Scaled(float k) { var r = new Vector2[n]; for (int i = 0; i < n; i++) r[i] = c + (girdle[i] - c) * k; return r; }
        var mid = convex ? Scaled(1f - table * 0.45f) : Inset(girdle, table * 0.45f);
        var top = convex ? Scaled(1f - table) : Inset(girdle, table);
        foreach (var q in girdle) m.V.Add(new Vector3(q, 0f));                   // 0..n-1 cintura
        foreach (var q in top) m.V.Add(new Vector3(q, crown));                   // n..2n-1 mesa
        for (int i = 0; i < n; i++)                                              // 2n..3n-1 facetas-estrela
        {
            var q = (mid[i] + mid[(i + 1) % n]) * 0.5f;
            m.V.Add(new Vector3(q, crown * 0.55f));
        }
        m.V.Add(new Vector3(c, crown)); int tc = m.V.Count - 1;
        m.V.Add(new Vector3(c.X, c.Y - 0.03f, -depth)); int cul = m.V.Count - 1;
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n, g0 = i, g1 = j, t0 = n + i, t1 = n + j, s = 2 * n + i;
            m.F.Add((g0, g1, s, 0)); m.F.Add((g0, s, t0, 0)); m.F.Add((g1, t1, s, 0)); m.F.Add((t0, s, t1, 0));
            m.F.Add((t0, t1, tc, 1));
            m.F.Add((g1, g0, cul, 0));
        }
        return m;
    }

    /// <summary>Contorno de gota (corte pera): redondo embaixo, afinando até a ponta em cima. Anti-horário.</summary>
    internal static Vector2[] Pear(int n, float w = 0.56f, float h = 0.56f, float cy = -0.20f, float tip = 1.62f)
    {
        var p = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            float a = i / (float)n * MathF.Tau;
            float x = MathF.Sin(a), y = -MathF.Cos(a);
            if (y > 0f) { x *= MathF.Pow(1f - y, 0.9f); y *= tip; }
            p[i] = new Vector2(-x * w, y * h + cy);      // -x: anti-horário com y para cima
        }
        return p;
    }

    /// <summary>Rasteriza a pedra girada (yaw em torno de y, pitch em torno de x). Supersampling 2x.</summary>
    // Centro e número de lados da mesa da pedra que está sendo renderizada (para o reflexo interno).
    [ThreadStatic] static Vector2 TableC;
    [ThreadStatic] static float TableSides;

    internal static float[] Render(Mesh m, float yaw, float pitch, int size, GemMat mat, float fit = 0.92f)
    {
        int S = size * 2;
        var col = new Vector3[S * S]; var alpha = new float[S * S]; var zb = new float[S * S];
        Array.Fill(zb, -1e9f);
        var R = Matrix4x4.CreateRotationX(pitch) * Matrix4x4.CreateRotationY(yaw);
        var P = new Vector3[m.V.Count];
        for (int i = 0; i < P.Length; i++) P[i] = Vector3.Transform(m.V[i], R);
        {
            int nt = 0; var c = Vector2.Zero;
            foreach (var f in m.F) if (f.kind == 1) { nt++; c += new Vector2(P[f.c].X, P[f.c].Y); }
            TableC = nt > 0 ? c / nt : Vector2.Zero; TableSides = Math.Max(8, nt);
        }
        float sc = S * 0.5f * fit, cx = S * 0.5f, cy = S * 0.5f;
        var L = Vector3.Normalize(new Vector3(-0.45f, 0.65f, 0.62f));
        var Hh = Vector3.Normalize(L + Vector3.UnitZ);
        foreach (var (ia, ib, ic, kind) in m.F)
        {
            var a = P[ia]; var b = P[ib]; var c = P[ic];
            var nrm = Vector3.Cross(b - a, c - a); float ln = nrm.Length();
            if (ln < 1e-9f) continue;
            nrm /= ln; if (nrm.Z < 0f) nrm = -nrm;
            // Cor da faceta.
            Vector3 fc;
            if (mat.Matte)
            {
                var bc = kind == 2 ? mat.Alt : mat.Base;
                float ndl = MathF.Max(0f, Vector3.Dot(nrm, L));
                float spec = MathF.Pow(MathF.Max(0f, Vector3.Dot(nrm, Hh)), mat.SpecPow) * mat.Gloss;
                float rim = MathF.Pow(1f - MathF.Abs(nrm.Z), 2f) * MathF.Max(0f, -nrm.X * 0.3f - nrm.Y * 0.7f + 0.3f);
                fc = bc * (mat.Ambient + (1.13f - mat.Ambient) * ndl) + Vector3.Lerp(bc, Vector3.One, 0.5f) * spec + mat.Rim * (rim * 0.9f);
            }
            else if (mat.Metal)
            {
                float ndl = MathF.Max(0f, Vector3.Dot(nrm, L));
                var refl = Vector3.UnitZ - 2f * nrm * nrm.Z;
                float env = MathF.Pow(0.5f + 0.5f * MathF.Sin(refl.X * 4f + refl.Y * 5f + 1f), 3f);
                float spec = MathF.Pow(MathF.Max(0f, Vector3.Dot(nrm, Hh)), 50f);
                float ao = 0.45f + 0.55f * nrm.Z;                          // dobras do metal mais escuras
                fc = (mat.Base * (0.04f + 0.85f * ndl * ndl + 0.75f * env) + Vector3.Lerp(mat.Base, Vector3.One, 0.6f) * (spec * 1.3f)) * ao;
            }
            else if (kind == 1)
            {
                // Mesa: plana, mostra o fundo da pedra com reflexos internos que mudam ao girar.
                float k = 0.5f + 0.5f * MathF.Sin(yaw * 6f + 1f);
                fc = mat.Deep * (0.55f + 0.45f * k);
                if (mat.Fire) fc += Hue((yaw * 0.9f + 0.3f) % 1f + (yaw < 0 ? 1f : 0f)) * (0.15f * k);
            }
            else
            {
                float ndl = MathF.Max(0f, Vector3.Dot(nrm, L));
                var refl = Vector3.UnitZ - 2f * nrm * nrm.Z;
                float env = MathF.Pow(0.5f + 0.5f * MathF.Sin(refl.X * 9f + refl.Y * 7f), 12f);
                float spec = MathF.Pow(MathF.Max(0f, Vector3.Dot(nrm, Hh)), 120f);
                // Reflexo colorido pela própria pedra (não branco puro), só nas facetas mais viradas para a luz.
                var tint = Vector3.Lerp(mat.Base, Vector3.One, 0.45f);
                if (mat.Fire)
                {
                    // Cor do "fogo" do diamante muda com a direção do reflexo.
                    float hue = (refl.X * 1.7f + refl.Y * 2.3f + yaw * 0.8f) % 1f; if (hue < 0f) hue += 1f;
                    tint = Hue(hue) * 0.75f + Vector3.One * 0.35f;
                }
                fc = mat.Base * (0.10f + MathF.Pow(0.30f + 0.70f * ndl, 1.8f)) + tint * (env * mat.Sparkle) + tint * (spec * 0.6f);
            }
            float ax = cx + a.X * sc, ay = cy + a.Y * sc, bx = cx + b.X * sc, by = cy + b.Y * sc, qx = cx + c.X * sc, qy = cy + c.Y * sc;
            int x0 = Math.Max(0, (int)MathF.Floor(MathF.Min(ax, MathF.Min(bx, qx)))), x1 = Math.Min(S - 1, (int)MathF.Ceiling(MathF.Max(ax, MathF.Max(bx, qx))));
            int y0 = Math.Max(0, (int)MathF.Floor(MathF.Min(ay, MathF.Min(by, qy)))), y1 = Math.Min(S - 1, (int)MathF.Ceiling(MathF.Max(ay, MathF.Max(by, qy))));
            float den = (by - qy) * (ax - qx) + (qx - bx) * (ay - qy);
            if (MathF.Abs(den) < 1e-6f) continue;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float w0 = ((by - qy) * (px - qx) + (qx - bx) * (py - qy)) / den;
                    float w1 = ((qy - ay) * (px - qx) + (ax - qx) * (py - qy)) / den;
                    float w2 = 1f - w0 - w1;
                    if (w0 < -1e-4f || w1 < -1e-4f || w2 < -1e-4f) continue;
                    float z = w0 * a.Z + w1 * b.Z + w2 * c.Z;
                    int i = y * S + x;
                    if (z <= zb[i]) continue;
                    zb[i] = z;
                    var pc = fc;
                    if (kind == 1 && mat.Clear)
                    {
                        // Gelo: mesa lisa com um reflexo suave de céu que corre ao girar.
                        float lx = (px - cx) / sc - TableC.X, ly = (py - cy) / sc - TableC.Y;
                        float band = MathF.Exp(-MathF.Pow((lx * 0.8f + ly * 0.6f + yaw * 0.5f - 0.05f) / 0.08f, 2f));
                        float frost = Noise3(new Vector3(lx * 6f, ly * 6f, 2.7f)) * 0.7f + Noise3(new Vector3(lx * 12f, ly * 12f, 5.1f)) * 0.3f;
                        pc = Vector3.Lerp(mat.Deep, mat.Base, 0.55f) * (0.62f + 0.30f * frost) + Vector3.Lerp(mat.Base, Vector3.One, 0.6f) * band * 0.55f;
                    }
                    else if (kind == 1)
                    {
                        // Mesa: não é plana na aparência. Através dela se vê o pavilhão refletindo:
                        // setores claros e escuros (as "setas" do brilhante) com o fogo colorido.
                        float lx = (px - cx) / sc - TableC.X, ly = (py - cy) / sc - TableC.Y;
                        float ang = MathF.Atan2(ly, lx), rad = MathF.Sqrt(lx * lx + ly * ly);
                        float sect = MathF.Abs(MathF.Sin(ang * TableSides * 0.5f + yaw * 3f));
                        float arrows = MathF.Pow(sect, 3f);
                        float ring = 0.5f + 0.5f * MathF.Cos(rad * 38f - yaw * 4f);
                        float bright = Math.Clamp(0.25f + 0.75f * arrows * (0.6f + 0.4f * ring), 0f, 1f);
                        pc = mat.Deep * 0.55f + Vector3.Lerp(mat.Base, Vector3.One, 0.5f) * bright * 0.85f;
                        if (mat.Fire) pc += Hue(((ang / MathF.Tau + 1f) * 2f + yaw) % 1f) * (0.30f * (1f - arrows));
                        pc *= 0.85f + 0.15f * (1f - Math.Clamp(rad / 0.4f, 0f, 1f));
                    }
                    // Arestas claras entre as facetas (a mesa fica lisa).
                    float edgeW = 1.6f / (S / 256f) * 0.012f;
                    if (mat.Edges && kind == 0 && (w0 < edgeW || w1 < edgeW || w2 < edgeW)) pc = pc * 0.8f + Vector3.Lerp(mat.Base, Vector3.One, 0.35f) * 0.3f;
                    col[i] = pc; alpha[i] = 1f;
                }
        }
        // Reduz 2x (antisserrilhado) para o formato de GemArt (y para cima: linha 0 embaixo).
        var outp = new float[size * size * 4];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Vector3 s = Vector3.Zero; float a = 0f;
                for (int dy = 0; dy < 2; dy++)
                    for (int dx = 0; dx < 2; dx++)
                    {
                        int i = (y * 2 + dy) * S + x * 2 + dx;
                        s += col[i] * alpha[i]; a += alpha[i];
                    }
                int o = (y * size + x) * 4;
                if (a > 0f) s /= a;
                outp[o] = Math.Clamp(s.X, 0f, 1f); outp[o + 1] = Math.Clamp(s.Y, 0f, 1f); outp[o + 2] = Math.Clamp(s.Z, 0f, 1f);
                outp[o + 3] = a / 4f;
            }
        return outp;
    }

    /// <summary>Brilho do coração dentro da gota (fica no bojo, recortado pela gota).</summary>
    internal static float[] HeartGlow(int n)
    {
        var pear = Pear(96);
        var px = new float[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var P = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                bool ins = false;
                for (int i = 0, j = pear.Length - 1; i < pear.Length; j = i++)
                    if ((pear[i].Y > P.Y) != (pear[j].Y > P.Y) && P.X < (pear[j].X - pear[i].X) * (P.Y - pear[i].Y) / (pear[j].Y - pear[i].Y) + pear[i].X) ins = !ins;
                float inside = ins ? 1f : 0f;
                float r = (P - new Vector2(0f, -0.22f)).Length();
                float a = (MathF.Exp(-Sq(r / 0.30f)) * 0.9f + MathF.Exp(-Sq(r / 0.12f)) * 0.6f) * (0.35f + 0.65f * inside);
                int o = (y * n + x) * 4;
                px[o] = 1f; px[o + 1] = 0.30f + 0.4f * MathF.Exp(-Sq(r / 0.12f)); px[o + 2] = 0.30f; px[o + 3] = Math.Clamp(a, 0f, 1f);
            }
        return px;
    }

}
