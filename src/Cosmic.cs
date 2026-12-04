using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Threading.Tasks;

namespace CorrenteRapida;

// ─────────────────────────────────────────────────────────────────────────────
// Sangue (eclipse com morcegos), Corrompida (planeta infestado) e Gelo (cristal com satélites).
// As texturas pesadas são geradas uma vez (em segundo plano) e ficam salvas em disco; o resto é
// montado em tempo real a partir de sprites.
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Geradores das texturas e cache em disco.</summary>
internal static class Cosmos
{
    /// <summary>Pasta do cache (definida pelo plugin). Nula: gera sempre, sem salvar.</summary>
    internal static string? CacheDir;
    const string Ver = "c1";   // trocar quando mudar a arte, para regerar o cache

    /// <summary>Lê a textura do disco ou gera e salva (RGBA 8 bits, que é o que o atlas usa mesmo).</summary>
    internal static float[] Cached(string key, int n, Func<float[]> gen)
    {
        string? path = CacheDir == null ? null : Path.Combine(CacheDir, $"{Ver}_{key}_{n}.raw");
        if (path != null)
        {
            try
            {
                if (File.Exists(path))
                {
                    var b = File.ReadAllBytes(path);
                    if (b.Length == n * n * 4)
                    {
                        var px = new float[b.Length];
                        for (int i = 0; i < b.Length; i++) px[i] = b[i] / 255f;
                        return px;
                    }
                }
            }
            catch { /* cache corrompido ou inacessível: gera de novo */ }
        }
        var r = gen();
        if (path != null)
        {
            try
            {
                Directory.CreateDirectory(CacheDir!);
                var b = new byte[r.Length];
                for (int i = 0; i < r.Length; i++) b[i] = (byte)Math.Clamp((int)(r[i] * 255f + 0.5f), 0, 255);
                string tmp = path + ".tmp";
                File.WriteAllBytes(tmp, b);
                File.Move(tmp, path, true);
            }
            catch { /* sem disco: só não fica salvo */ }
        }
        return r;
    }

    // ───────── utilitários ─────────
    internal static float Sq(float x) => x * x;
    internal static float Cl(float x) => Math.Clamp(x, 0f, 1f);
    internal static float H(int k) { uint h = (uint)k * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; return (h & 0xFFFFFF) / 16777216f; }
    static float Fbm(Vector3 p) { float s = 0, a = 0.5f; for (int i = 0; i < 4; i++) { s += a * Gem3D.Noise3(p); p *= 2.03f; a *= 0.5f; } return s; }
    static (float, float, Vector3) Worley3(Vector3 p)
    {
        var c = new Vector3(MathF.Floor(p.X), MathF.Floor(p.Y), MathF.Floor(p.Z)); float f1 = 9, f2 = 9; Vector3 best = p;
        for (int z = -1; z <= 1; z++) for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
        {
            var g = c + new Vector3(x, y, z); int k = (int)g.X * 73856093 ^ (int)g.Y * 19349663 ^ (int)g.Z * 83492791;
            var fp = g + new Vector3(H(k), H(k + 1), H(k + 2)); float d = (p - fp).LengthSquared();
            if (d < f1) { f2 = f1; f1 = d; best = fp; } else if (d < f2) f2 = d;
        }
        return (MathF.Sqrt(f1), MathF.Sqrt(f2), best);
    }
    static float Over(ref Vector3 col, float a, Vector3 c2, float a2) { float o = a2 + a * (1 - a2); if (o > 0) col = (c2 * a2 + col * a * (1 - a2)) / o; return o; }
    static Vector3 Hue(float h) { h = (h % 1f + 1f) % 1f; return new Vector3(Cl(MathF.Abs(h * 6f - 3f) - 1f), Cl(2f - MathF.Abs(h * 6f - 2f)), Cl(2f - MathF.Abs(h * 6f - 4f))); }
    internal static float EaseBack(float t) { t = Cl(t); const float c1 = 1.70158f, c3 = c1 + 1f; return 1f + c3 * MathF.Pow(t - 1f, 3f) + c1 * MathF.Pow(t - 1f, 2f); }

    internal delegate (Vector3 c, float a) Shader(Vector2 P);
    /// <summary>Pinta n×n com ss×ss amostras por pixel; linhas de baixo para cima, alfa reto.
    /// Usa até metade dos núcleos (só roda na primeira vez, depois vem do cache).</summary>
    internal static float[] Paint(int n, Shader f, int ss = 2)
    {
        var px = new float[n * n * 4];
        var opt = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };
        Parallel.For(0, n, opt, y =>
        {
            for (int x = 0; x < n; x++)
            {
                Vector3 acc = Vector3.Zero; float al = 0;
                for (int sy = 0; sy < ss; sy++) for (int sx = 0; sx < ss; sx++)
                {
                    var P = new Vector2((x + (sx + 0.5f) / ss) / n * 2f - 1f, (y + (sy + 0.5f) / ss) / n * 2f - 1f);
                    var (c, a) = f(P); a = Cl(a) * Cl((0.995f - MathF.Max(MathF.Abs(P.X), MathF.Abs(P.Y))) / 0.06f);   // nada encosta na borda do quadro
                    acc += c * a; al += a;
                }
                if (al <= 0) continue;
                int o = (y * n + x) * 4; acc /= al;
                px[o] = Cl(acc.X); px[o + 1] = Cl(acc.Y); px[o + 2] = Cl(acc.Z); px[o + 3] = al / (ss * ss);
            }
        });
        return px;
    }
    /// <summary>Brilho redondo (cor fixa), para partículas, clarões e essências.</summary>
    internal static float[] Glow(int n, Vector3 core, Vector3 edge, float hard) => Paint(n, P =>
    {
        float r = P.Length();
        float a = MathF.Exp(-Sq(r / hard)) + MathF.Exp(-Sq(r / 0.55f)) * 0.35f;
        return (Vector3.Lerp(edge, core, Cl(MathF.Exp(-Sq(r / (hard * 0.6f))))), a);
    });

    // ═════════════════════════════ SANGUE: eclipse ═════════════════════════════
    internal const float EclR0 = 0.46f; internal static readonly Vector2 EclC = new(0f, -0.03f);

    /// <summary>Coroa do eclipse com raios e contas de Baily; disco escuro da lua com manchas fracas.</summary>
    internal static float[] Eclipse(int n, float ph)
    {
        const float R0 = EclR0; float pa = ph * MathF.Tau;
        return Paint(n, P0 =>
        {
            var P = P0 - EclC; float r = P.Length(), an = MathF.Atan2(P.Y, P.X);
            Vector3 col; float a;
            if (r <= R0)
            {
                float k = r / R0;
                float m = Fbm(new Vector3(P.X * 4f + 3f, P.Y * 4f, 0.7f));
                col = new Vector3(0.20f, 0.02f, 0.035f) * (0.4f + 1.2f * m) * (1f - 0.45f * k * k);
                col += new Vector3(0.35f, 0.03f, 0.05f) * MathF.Exp(-(1f - k) / 0.06f) * 0.5f;
                float rim = MathF.Exp(-(R0 - r) / 0.012f); col = Vector3.Lerp(col, new Vector3(1f, 0.55f, 0.5f), rim * 0.8f);
                return (col, 1f);
            }
            float dr = r - R0;
            float I = MathF.Exp(-dr / 0.014f) + MathF.Exp(-dr / 0.06f) * 0.45f;
            var cc = new Vector3(1f, 0.80f, 0.76f);
            float S(float s) { float n1 = Gem3D.Noise3(new Vector3(MathF.Cos(an) * 7f, MathF.Sin(an) * 7f, s * 0.8f)), n2 = Gem3D.Noise3(new Vector3(MathF.Cos(an) * 2.2f + 5f, MathF.Sin(an) * 2.2f, s * 0.6f + 3f)); return MathF.Pow(n1, 2.2f) * 1.6f + MathF.Pow(n2, 2f) * 1.2f; }
            float st = S(ph) + (S(ph - 1f) - S(ph)) * ph;   // fase cruzada: o loop fecha sem salto
            float fine = 0.55f + 0.45f * Gem3D.Noise3(new Vector3(MathF.Cos(an) * 26f, MathF.Sin(an) * 26f, MathF.Sin(pa) * 0.5f + dr * 2f));
            float len = 0.04f + 0.13f * st;
            float ray = MathF.Exp(-dr / len) * (0.25f + 0.9f * st) * fine * Cl((0.97f - r) / 0.22f);
            var rc = Vector3.Lerp(new Vector3(1f, 0.70f, 0.65f), new Vector3(0.85f, 0.04f, 0.08f), Cl(dr / 0.16f));
            cc = (cc * I + rc * ray) / MathF.Max(I + ray, 1e-3f); I += ray;
            for (int b = 0; b < 5; b++)
            {
                if (b == 2) continue;   // o do meio é o anel de diamante (sprite à parte)
                float ba = 2.25f + (b - 2) * 0.09f + 0.01f * MathF.Sin(pa + b); var bp = new Vector2(MathF.Cos(ba), MathF.Sin(ba)) * (R0 + 0.004f);
                float fk = 0.6f + 0.4f * MathF.Sin(pa * 2f + b * 1.7f); I += MathF.Exp(-(P - bp).LengthSquared() / 0.00025f) * fk;
            }
            a = Cl(I) * Cl((0.99f - r) / 0.10f);
            return (cc, a);
        }, 3);
    }
    /// <summary>Lua cheia vermelha (cobre o eclipse com a Corrente encaixada).</summary>
    internal static float[] MoonLit(int n) => Paint(n, P0 =>
    {
        var P = P0 - EclC; float r = P.Length() / EclR0; if (r > 1.02f) return (Vector3.Zero, 0);
        float h = MathF.Sqrt(MathF.Max(0f, 1f - r * r));
        float mar = Fbm(new Vector3(P.X / EclR0 * 1.7f + 7f, P.Y / EclR0 * 1.7f, 1.1f));
        float crat = Fbm(new Vector3(P.X / EclR0 * 7f, P.Y / EclR0 * 7f, 4.2f));
        float lum = (0.55f + 0.45f * h) * (1f - 0.30f * Cl((mar - 0.45f) * 6f)) * (0.85f + 0.3f * crat);
        return (new Vector3(0.62f, 0.07f, 0.07f) * lum, Cl((1f - r) * EclR0 * n * 0.5f + 0.5f));
    }, 3);
    internal static float[] BloodHalo(int n) => Paint(n, P =>
    {
        float r = (P - EclC).Length(); float a = MathF.Exp(-Sq((r - 0.40f) / 0.30f)) * 0.55f * Cl((0.99f - r) / 0.15f);
        return (new Vector3(0.75f, 0.02f, 0.08f), a);
    });
    /// <summary>Anel de diamante: estrela de quatro pontas.</summary>
    internal static float[] Flare(int n) => Paint(n, P =>
    {
        float r = P.Length();
        float st = MathF.Exp(-MathF.Abs(P.Y) / 0.02f) * MathF.Exp(-MathF.Abs(P.X) / 0.5f) + MathF.Exp(-MathF.Abs(P.X) / 0.02f) * MathF.Exp(-MathF.Abs(P.Y) / 0.5f);
        return (new Vector3(1f, 0.92f, 0.9f), MathF.Exp(-Sq(r / 0.10f)) + st * 0.9f + MathF.Exp(-Sq(r / 0.35f)) * 0.3f);
    });
    internal static float[] Stars(int n) => Paint(n, P =>
    {
        float a = 0;
        for (int k = 0; k < 14; k++)
        {
            float an = H(k) * MathF.Tau, rr = 0.68f + 0.28f * H(k + 50); var s = new Vector2(MathF.Cos(an), MathF.Sin(an)) * rr;
            a += MathF.Exp(-(P - s).LengthSquared() / 0.00012f) * (0.5f + 0.5f * H(k + 9));
        }
        return (new Vector3(1f, 0.85f, 0.85f), a);
    });
    /// <summary>Morcego de frente: flap -1 (asas embaixo) .. 1 (em cima); a envergadura encolhe nos extremos.</summary>
    static bool BatShape(Vector2 p, float flap)
    {
        float span = 0.80f + 0.20f * MathF.Cos(flap * 1.3f); float ax = MathF.Abs(p.X) / span; if (ax > 1f) return false;
        float lift = flap * 0.55f;
        float wingTop = 0.06f + lift * ax * ax * 1.1f + 0.18f * ax * (1f - ax);
        float scal = 0.07f * MathF.Abs(MathF.Sin(ax * MathF.PI * 3f)) * (ax > 0.3f ? 1f : 0f);
        float wingBot = wingTop - (0.36f * (1f - ax) + 0.04f) + scal;
        bool body = Sq(p.X / 0.12f) + Sq((p.Y + 0.02f) / 0.26f) < 1f; bool head = Sq(p.X / 0.09f) + Sq((p.Y - 0.20f) / 0.09f) < 1f;
        float ex = MathF.Abs(p.X); bool ear = ex < 0.09f && ex > 0.02f && p.Y > 0.22f && p.Y < 0.41f - ex * 0.6f;
        return body || head || ear || (ax * span > 0.06f && p.Y < wingTop && p.Y > wingBot);
    }
    internal const float BatScale = 0.75f;   // o morcego ocupa ±0,75 da textura
    internal static float[] Bat(int n, float flap) => Paint(n, P =>
    {
        var lp = P / BatScale;
        if (!BatShape(lp, flap)) return (Vector3.Zero, 0);
        bool rim = false;
        foreach (var dd in new[] { new Vector2(0.07f, 0), new Vector2(-0.07f, 0), new Vector2(0, 0.07f), new Vector2(0, -0.07f) })
            if (!BatShape(lp + dd, flap)) rim = true;
        return (rim ? new Vector3(0.95f, 0.18f, 0.20f) : new Vector3(0.07f, 0.0f, 0.015f), 1f);
    }, 3);
    /// <summary>Gota de sangue com brilho: cabeça redonda embaixo, rastro afinando para cima.</summary>
    internal static float[] BloodDrop(int n) => Paint(n, P =>
    {
        var c = new Vector2(0f, -0.35f); const float rad = 0.42f;
        var d = P - c; float r = d.Length();
        if (r < rad)
        {
            float k = r / rad; var hl = d / rad - new Vector2(-0.35f, 0.4f);
            var col = Vector3.Lerp(new Vector3(0.75f, 0.03f, 0.08f), new Vector3(0.25f, 0f, 0.02f), k * k);
            col += new Vector3(1f, 0.8f, 0.8f) * MathF.Exp(-hl.LengthSquared() / 0.06f);
            return (col, 1f);
        }
        if (P.Y > c.Y && P.Y < 0.95f)
        {
            float u = (P.Y - c.Y) / (0.95f - c.Y); float w = rad * (1f - u);
            if (MathF.Abs(P.X) < w) return (new Vector3(0.7f, 0.03f, 0.08f), (1f - u) * 0.85f);
        }
        return (Vector3.Zero, 0);
    }, 3);

    /// <summary>Bolha de sangue redonda com brilho (para o filete da chuva).</summary>
    internal static float[] BloodBall(int n) => Paint(n, P =>
    {
        float r = P.Length() / 0.8f; if (r > 1f) return (Vector3.Zero, 0);
        var hl = P / 0.8f - new Vector2(-0.35f, 0.4f);
        var col = Vector3.Lerp(new Vector3(0.70f, 0.03f, 0.08f), new Vector3(0.28f, 0f, 0.02f), r * r) + new Vector3(1f, 0.75f, 0.75f) * MathF.Exp(-hl.LengthSquared() / 0.05f) * 0.8f;
        return (col, Cl((1f - r) * n * 0.4f + 0.5f));
    }, 3);

    // ═════════════════════════════ CORROMPIDA: planeta ═════════════════════════════
    static readonly Vector3 Gr = new(0.45f, 1f, 0.25f), GrHot = new(0.85f, 1f, 0.7f), Pu = new(0.55f, 0.18f, 0.85f);
    internal const float PR0 = 0.56f;
    internal sealed class PlanetMap { public int W, Hh; public float[] Cell = null!, Cell2 = null!, F1 = null!, Gap = null!, Lil = null!, Zone = null!, Rock = null!; }
    internal static PlanetMap BuildMap(float cover)
    {
        var m = new PlanetMap { W = 1024, Hh = 512 }; int n = m.W * m.Hh;
        m.Cell = new float[n]; m.Cell2 = new float[n]; m.F1 = new float[n]; m.Gap = new float[n]; m.Lil = new float[n]; m.Zone = new float[n]; m.Rock = new float[n];
        var opt = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };
        Parallel.For(0, m.Hh, opt, j =>
        {
            for (int i = 0; i < m.W; i++)
            {
                float lon = (i + 0.5f) / m.W * MathF.Tau, lat = ((j + 0.5f) / m.Hh - 0.5f) * MathF.PI;
                var q = new Vector3(MathF.Cos(lat) * MathF.Sin(lon), MathF.Sin(lat), MathF.Cos(lat) * MathF.Cos(lon));
                var (f1, f2, fp) = Worley3(q * 4f); int k = j * m.W + i; int id = (int)(fp.X * 977) ^ (int)(fp.Y * 1931) * 7 ^ (int)(fp.Z * 3571) * 13;
                m.Cell[k] = H(id); m.Cell2[k] = H(id + 99); m.F1[k] = f1; m.Gap[k] = f2 - f1;
                m.Zone[k] = Cl((Fbm(q * 1.8f + new Vector3(4, 1, 2)) + cover * 0.55f - 0.78f) * 6f);
                m.Lil[k] = Cl((Fbm(q * 2.6f + new Vector3(11, 3, 7)) - 0.47f) * 6f); m.Rock[k] = Fbm(q * 3f);
            }
        });
        return m;
    }
    static int Tex(PlanetMap m, Vector3 d)
    {
        float lon = MathF.Atan2(d.X, d.Z); if (lon < 0) lon += MathF.Tau; float lat = MathF.Asin(Math.Clamp(d.Y, -1f, 1f));
        int i = Math.Min(m.W - 1, (int)(lon / MathF.Tau * m.W)); int j = Math.Clamp((int)((lat / MathF.PI + 0.5f) * m.Hh), 0, m.Hh - 1); return j * m.W + i;
    }
    /// <summary>Altura: placas roxas em erupção sobem acima das outras (topo quase plano, borda reta = paredão).</summary>
    static float Hgt(PlanetMap m, int k, float ph)
    {
        float er = m.Lil[k] * m.Zone[k]; float h = 0.004f * m.Rock[k];
        if (m.Gap[k] < 0.05f) h -= 0.010f * (1f - m.Gap[k] / 0.05f) * m.Zone[k];
        if (er > 0.45f && m.Cell[k] < 0.62f) { float rise = 0.06f + 0.10f * m.Cell2[k]; rise *= 0.85f + 0.15f * MathF.Sin((ph * 2f + m.Cell2[k]) * MathF.Tau); h += rise * Cl((er - 0.45f) * 4f) * (1f - 0.25f * m.F1[k]); }
        return h;
    }
    /// <summary>Planeta infestado com relevo de verdade (raymarch no mapa de altura): uma volta inteira por loop.</summary>
    internal static float[] Planet(PlanetMap m, int n, float ph) => Paint(n, P =>
    {
        float rmax = PR0 * 1.20f; float r2 = P.LengthSquared(); if (r2 >= rmax * rmax) return (Vector3.Zero, 0);
        var rot = Matrix4x4.CreateRotationY(ph * MathF.Tau);
        float Sur(Vector3 dv, out int k) { var dd = Vector3.Transform(dv, rot); k = Tex(m, dd); return PR0 * (1f + Hgt(m, k, ph)); }
        float z = MathF.Sqrt(rmax * rmax - r2); const float dz = 0.0035f; Vector3 hit = default; int kk = 0; bool got = false;
        for (float zz = z; zz > -z; zz -= dz)
        {
            var p = new Vector3(P.X, P.Y, zz); float L = p.Length();
            if (L < PR0 * 0.97f) { hit = p; got = true; Sur(p / L, out kk); break; }
            float S = Sur(p / L, out _);
            if (L <= S)
            {
                float lo = zz, hi = zz + dz;
                for (int it = 0; it < 6; it++) { float mid = (lo + hi) * 0.5f; var pm = new Vector3(P.X, P.Y, mid); float Lm = pm.Length(); if (Lm <= Sur(pm / Lm, out _)) lo = mid; else hi = mid; }
                hit = new Vector3(P.X, P.Y, lo); Sur(Vector3.Normalize(hit), out kk); got = true; break;
            }
        }
        if (!got) return (Vector3.Zero, 0);
        var dir = Vector3.Normalize(hit); var dloc = Vector3.Transform(dir, rot);
        var t1 = Vector3.Normalize(Vector3.Cross(dir, Vector3.UnitY)); var t2 = Vector3.Cross(t1, dir);
        const float e = 0.010f; float s0 = Sur(dir, out _);
        float g1 = (Sur(Vector3.Normalize(dir + t1 * e), out _) - Sur(Vector3.Normalize(dir - t1 * e), out _)) / (2 * e * s0);
        float g2 = (Sur(Vector3.Normalize(dir + t2 * e), out _) - Sur(Vector3.Normalize(dir - t2 * e), out _)) / (2 * e * s0);
        var Nn = Vector3.Normalize(dir - t1 * g1 * 0.6f - t2 * g2 * 0.6f);
        var Ld = Vector3.Normalize(new Vector3(-0.55f, 0.55f, 0.62f)); float ndl = MathF.Max(0, Vector3.Dot(Nn, Ld));
        float sh = 1f; for (int i = 1; i <= 12; i++) { var ps = hit + Ld * 0.011f * i; float L = ps.Length(); if (L < Sur(ps / L, out _)) { sh = 0.30f; break; } }   // sombra dos blocos
        float day = Cl(Vector3.Dot(dir, Ld) * 2.2f + 0.35f);   // lado noturno
        float zone = m.Zone[kk], lil = m.Lil[kk];
        float er = lil * zone; float h = Hgt(m, kk, ph); float wall = Cl((1f - Vector3.Dot(Nn, dir)) * 3f);
        float pulse = 0.75f + 0.25f * MathF.Sin(ph * MathF.Tau * 6f - m.F1[kk] * 10f);
        var lilac = new Vector3(0.70f, 0.36f, 1f); var lilacHot = new Vector3(0.94f, 0.80f, 1f);
        var col = Vector3.Lerp(new Vector3(0.07f, 0.035f, 0.09f), new Vector3(0.26f, 0.17f, 0.29f), m.Rock[kk]);
        if (h > 0.03f) col = Vector3.Lerp(new Vector3(0.24f, 0.15f, 0.30f), new Vector3(0.40f, 0.28f, 0.46f), m.Rock[kk] * 0.5f + 0.25f);
        col *= (0.12f + 1.0f * ndl * sh) * (0.40f + 0.60f * day);
        col += new Vector3(0.9f, 0.85f, 1f) * MathF.Pow(MathF.Max(0, Vector3.Dot(Nn, Vector3.Normalize(Ld + Vector3.UnitZ))), 30f) * 0.18f * sh * (h > 0.03f ? 1f : 0.4f);
        float gap = m.Gap[kk];
        float vein = MathF.Exp(-Sq(gap / (0.030f + 0.03f * er)));
        float emis = 1.15f * (0.9f + 0.25f * (1f - day));   // as veias acendem mais no escuro
        var vc = Vector3.Lerp(Vector3.Lerp(Gr, GrHot, vein * 0.5f), Vector3.Lerp(lilac, lilacHot, vein * 0.6f), lil);
        col = Vector3.Lerp(col, vc * pulse * MathF.Min(emis, 1.6f), Cl(vein * zone * (h > 0.03f ? 0.5f : 1f) * emis));
        if (wall > 0.05f && er > 0.3f)
        {
            float lon = MathF.Atan2(dloc.X, dloc.Z); float hr = (hit.Length() - PR0) / PR0;
            float stv = Gem3D.Noise3(new Vector3(lon * 22f, hr * 18f + MathF.Sin(ph * MathF.Tau) * 2f, m.Cell2[kk] * 10f + MathF.Cos(ph * MathF.Tau) * 2f)); float flow = Cl((stv - 0.40f) * 4f);
            col = Vector3.Lerp(col * 0.6f, Vector3.Lerp(lilac, lilacHot, flow), wall * (0.45f + 0.55f * flow));   // líquido escorrendo pelos paredões
        }
        if (h < 0.02f && er > 0.3f)
        {
            float pool = Cl((Fbm(dloc * 9f + new Vector3(2, 8, 1)) - 0.50f) * 5f) * er; col = Vector3.Lerp(col, lilac * (0.8f + 0.3f * pulse), pool * 0.8f);
            col += new Vector3(1f, 0.95f, 1f) * pool * MathF.Pow(MathF.Max(0, Vector3.Dot(Nn, Vector3.Normalize(Ld + Vector3.UnitZ))), 20f) * 0.7f * sh;
        }
        col += Vector3.Lerp(Gr, new Vector3(0.7f, 0.4f, 1f), lil) * zone * 0.08f * (1f - vein);
        col += Pu * MathF.Pow(1f - MathF.Max(0, dir.Z), 3f) * 0.55f;
        return (col, 1f);
    }, 2);
    /// <summary>Névoa de esporos em volta (duas voltas por loop do planeta).</summary>
    internal static float[] Haze(int n, float ph) => Paint(n, P =>
    {
        const float R = 0.66f; float r = P.Length(); if (r > R) return (Vector3.Zero, 0); float z = MathF.Sqrt(1f - Sq(r / R));
        var q = Vector3.Transform(new Vector3(P.X / R, P.Y / R, z), Matrix4x4.CreateRotationY(ph * MathF.Tau * 2f));
        float c = Cl((Fbm(q * 3.2f + new Vector3(5, 2, 9)) - 0.52f) * 3f); float a = c * 0.22f * (0.4f + 0.6f * MathF.Pow(1f - z, 0.6f));
        return (Vector3.Lerp(new Vector3(0.55f, 0.85f, 0.45f), new Vector3(0.75f, 0.5f, 1f), Cl(q.Y * 0.5f + 0.5f)), a);
    });
    internal static float[] Atmo(int n) => Paint(n, P =>
    {
        float r = P.Length(); float a = MathF.Exp(-Sq((r - PR0 * 1.1f) / 0.09f)) * 0.7f * (r > PR0 * 1.03f ? 1f : 0.3f);
        return (Vector3.Lerp(Pu, Gr, 0.15f), a);
    });
    /// <summary>Filamento de micélio (vertical, de baixo para cima): verde por dentro, brilho roxo em volta.
    /// k = quadro da ondulação (0..frames).</summary>
    internal static float[] Hypha(int n, int k, int frames) => Paint(n, P =>
    {
        float ph = k / (float)frames * MathF.Tau;
        float u = P.Y * 0.5f + 0.5f; if (u < 0f || u > 1f) return (Vector3.Zero, 0);
        float cx = (0.18f * MathF.Sin(u * 7f + ph) + 0.08f * MathF.Sin(u * 17f - ph * 2f)) * MathF.Sin(u * MathF.PI);
        float w = 0.10f * (1f - u) * (0.8f + 0.2f * MathF.Sin(u * 30f)) + 0.03f;
        float d = MathF.Abs(P.X - cx) - w;
        for (int b = 0; b < 4; b++)   // ramificações curtas
        {
            float ub = 0.25f + b * 0.18f; float side = b % 2 == 0 ? 1f : -1f;
            float bx = cx + side * 0.04f, by = ub * 2f - 1f;
            var dir = Vector2.Normalize(new Vector2(side * 1f, 0.9f)); var q = new Vector2(P.X - bx, P.Y - by);
            float t = Math.Clamp(Vector2.Dot(q, dir), 0f, 0.30f); float db = (q - dir * t).Length() - 0.025f * (1f - t / 0.3f);
            d = MathF.Min(d, db);
        }
        var halo = new Vector3(0.72f, 0.38f, 1f);
        float core = Cl(-d * n * 0.25f + 0.5f), glow = MathF.Exp(-MathF.Max(d, 0f) / 0.08f) * 0.6f;
        var tc = Vector3.Lerp(new Vector3(0.12f, 0.35f, 0.07f), Gr, 0.5f + 0.5f * MathF.Sin(u * 12f - ph));
        return (core > 0.01f ? Vector3.Lerp(halo, tc, core) : halo, MathF.Max(core, glow));
    }, 2);
    /// <summary>Placas de crosta roxa erguidas pelo impacto: três prismas hexagonais (topo claro, paredes vazando lilás).</summary>
    internal static float[] Chunk(int n) => Paint(n, P =>
    {
        var lilac = new Vector3(0.70f, 0.36f, 1f); var lilacHot = new Vector3(0.94f, 0.80f, 1f);
        // (centro do topo, raio, altura da parede); desenhadas de trás para frente
        var plates = new[] { (new Vector2(-0.30f, 0.30f), 0.30f, 0.30f), (new Vector2(0.28f, 0.22f), 0.28f, 0.38f), (new Vector2(-0.02f, -0.05f), 0.34f, 0.45f) };
        static float Hex(Vector2 q, float r) { q = new Vector2(MathF.Abs(q.X), MathF.Abs(q.Y) / 0.55f); return MathF.Max(q.X * 0.866f + q.Y * 0.5f, q.Y) - r; }   // hexágono visto de cima, achatado
        Vector3 col = Vector3.Zero; float a = 0;
        // brilho lilás embaixo
        a = Over(ref col, a, lilac, MathF.Exp(-Sq((P - new Vector2(0f, -0.35f)).Length() / 0.45f)) * 0.55f);
        for (int i = 0; i < plates.Length; i++)
        {
            var (c, r, hgt) = plates[i];
            float dTop = Hex(P - c, r);
            // parede: entre o topo e o topo deslocado para baixo
            bool wall = false;
            for (int s2 = 0; s2 <= 12 && !wall; s2++) if (Hex(P - c + new Vector2(0f, hgt * s2 / 12f), r) < 0f && P.Y < c.Y) wall = true;
            if (dTop < 0f)
            {
                float g = Fbm(new Vector3(P.X * 7f + i, P.Y * 7f, 1f));
                var tc = Vector3.Lerp(new Vector3(0.30f, 0.20f, 0.36f), new Vector3(0.55f, 0.42f, 0.62f), g);
                float rim = Cl(1f + dTop / 0.035f);   // borda clara no topo
                tc = Vector3.Lerp(tc, new Vector3(0.78f, 0.66f, 0.86f), rim * (P.Y > c.Y ? 0.8f : 0.3f));
                a = Over(ref col, a, tc, 1f);
            }
            else if (wall)
            {
                float down = Cl((c.Y - P.Y) / hgt);   // o líquido acende mais perto da base
                var wc = Vector3.Lerp(new Vector3(0.20f, 0.10f, 0.28f) * (P.X < c.X ? 1.15f : 0.85f), lilac, 0.35f + 0.55f * down);
                a = Over(ref col, a, wc, 1f);
            }
        }
        return (col, a);
    }, 3);
    /// <summary>Onda verde de infecção a partir do ponto do impacto, presa ao disco do planeta (k de 0 a frames-1).</summary>
    internal static readonly Vector3 Impact = Vector3.Normalize(new Vector3(0.14f, 0.20f, MathF.Sqrt(1f - 0.14f * 0.14f - 0.20f * 0.20f)));
    internal static float[] Wave(int n, float kt) => Paint(n, P =>
    {
        float r = P.Length(); if (r > PR0 * 1.02f) return (Vector3.Zero, 0);
        float z = MathF.Sqrt(MathF.Max(0f, 1f - Sq(r / (PR0 * 1.02f)))); var dir = new Vector3(P.X, P.Y, z * PR0 * 1.02f); dir = Vector3.Normalize(dir);
        float d = MathF.Acos(Math.Clamp(Vector3.Dot(dir, Impact), -1f, 1f)); float wr = kt * 1.5f;
        float wave = MathF.Exp(-Sq((d - wr) / 0.07f)), inside = Cl((wr - d) / 0.12f) * 0.25f;
        float veins = Cl((Gem3D.Noise3(dir * 9f) - 0.45f) * 3f);
        return (Vector3.Lerp(Gr, GrHot, 0.5f), Cl(wave * (0.7f + 0.3f * veins) + inside * veins) * Cl((PR0 * 1.02f - r) * n * 0.5f));
    }, 2);

    // ═════════════════════════════ GELO: cristal ═════════════════════════════
    static readonly Vector3 Ice = new(0.62f, 0.85f, 1f), IceHot = new(0.92f, 0.98f, 1f), Deep = new(0.10f, 0.25f, 0.55f);
    static readonly Vector3 LdI = Vector3.Normalize(new Vector3(-0.55f, 0.55f, 0.62f));
    internal const float CrysS = 0.46f;
    static bool OctaHit(Vector2 P, Vector3 ctr, float S, Matrix4x4 M, out float tN, out float tF, out Vector3 nW, out Vector3 hp)
    {
        Matrix4x4.Invert(M, out var Mi); var ro = Vector3.Transform(new Vector3(P.X, P.Y, 2f) - ctr, Mi); var rd = Vector3.TransformNormal(new Vector3(0, 0, -1), Mi);
        tN = -9f; tF = 9f; var nN = Vector3.Zero; nW = default; hp = default;
        for (int sx = -1; sx <= 1; sx += 2) for (int sy = -1; sy <= 1; sy += 2) for (int sz = -1; sz <= 1; sz += 2)
        {
            var nv = new Vector3(sx, sy, sz) / MathF.Sqrt(3f); float dn = Vector3.Dot(rd, nv); float dist = S / MathF.Sqrt(3f) - Vector3.Dot(ro, nv);
            if (MathF.Abs(dn) < 1e-6f) { if (dist < 0) return false; continue; }
            float t = dist / dn; if (dn < 0) { if (t > tN) { tN = t; nN = nv; } } else { if (t < tF) tF = t; }
        }
        if (tN >= tF) return false; nW = Vector3.TransformNormal(nN, M); hp = ro + rd * tN; return true;
    }
    static Matrix4x4 CrysM(float ph) => Matrix4x4.CreateRotationY(ph * MathF.Tau / 4f) * Matrix4x4.CreateRotationX(0.35f);
    /// <summary>Camadas do cristal. layer 0: gaiola e poeira de trás; 1: o cristal; 2: gaiola e poeira da frente.
    /// Um loop = 1/4 de volta do octaedro (simetria), uma volta da poeira.</summary>
    internal static float[] Crystal(int n, float ph, int layer) => Paint(n, P =>
    {
        Vector3 col = Vector3.Zero; float a = 0; float pa = ph * MathF.Tau; float r = P.Length();
        var M = CrysM(ph);
        var Mc = Matrix4x4.CreateRotationY(-pa / 4f) * Matrix4x4.CreateRotationX(-0.25f) * Matrix4x4.CreateRotationZ(0.2f);
        var cv = new[] { new Vector3(1, 0, 0), new Vector3(-1, 0, 0), new Vector3(0, 1, 0), new Vector3(0, -1, 0), new Vector3(0, 0, 1), new Vector3(0, 0, -1) };
        float Cage(bool front)
        {
            float best = 0; const float SC = 0.70f;
            for (int i = 0; i < 6; i++) for (int j = i + 1; j < 6; j++)
            {
                if (Vector3.Dot(cv[i], cv[j]) < -0.5f) continue;
                var A = Vector3.Transform(cv[i] * SC, Mc); var B = Vector3.Transform(cv[j] * SC, Mc);
                var a2 = new Vector2(A.X, A.Y); var b2 = new Vector2(B.X, B.Y); var ab = b2 - a2; float u = Math.Clamp(Vector2.Dot(P - a2, ab) / ab.LengthSquared(), 0, 1);
                float zz = A.Z + (B.Z - A.Z) * u; if ((zz > 0) != front) continue;
                float d = (P - (a2 + ab * u)).Length(); float run = 0.5f + 0.5f * MathF.Sin(u * MathF.Tau * 2f - pa * 3f + i + j);
                best = MathF.Max(best, (Cl((0.006f - d) * n * 0.5f + 0.5f) + MathF.Exp(-d / 0.02f) * 0.35f) * (0.5f + 0.5f * run));
            }
            return Cl(best * (front ? 1f : 0.45f));
        }
        (Vector3, float) Dust(bool front)
        {
            const float tilt = 0.30f; float cs = MathF.Cos(-tilt), sn = MathF.Sin(-tilt);
            var q = new Vector2(P.X * cs - P.Y * sn, P.X * sn + P.Y * cs); q.Y /= 0.22f; if ((q.Y < 0) != front) return (Vector3.Zero, 0);
            float rr = q.Length(); if (rr < 0.55f || rr > 0.88f) return (Vector3.Zero, 0);
            float an = MathF.Atan2(q.Y, q.X) - pa; float g = Gem3D.Noise3(new Vector3(MathF.Cos(an) * 14f, MathF.Sin(an) * 14f, rr * 30f));
            float sp = MathF.Pow(Gem3D.Noise3(new Vector3(MathF.Cos(an) * 40f, MathF.Sin(an) * 40f, rr * 80f)), 10f) * 8f;
            float al = Cl((rr - 0.55f) / 0.05f) * Cl((0.88f - rr) / 0.05f) * (0.18f + 0.25f * g) + sp * 0.6f;
            return (Vector3.Lerp(Ice, IceHot, Cl(sp)), al * (front ? 1f : 0.6f));
        }
        if (layer == 0)
        {
            var (db, dba) = Dust(false); a = Over(ref col, a, db, dba);
            a = Over(ref col, a, IceHot, Cage(false));
            a = Over(ref col, a, new Vector3(0.6f, 0.85f, 1f), MathF.Exp(-Sq(r / 0.45f)) * 0.35f);
            return (col, a);
        }
        if (layer == 2)
        {
            a = Over(ref col, a, IceHot, Cage(true));
            var (df, dfa) = Dust(true); a = Over(ref col, a, df, dfa);
            return (col, a);
        }
        if (!OctaHit(P, Vector3.Zero, CrysS, M, out var tN, out var tF, out var Nv, out var hpL)) return (Vector3.Zero, 0);
        float edge = MathF.Min(MathF.Min(MathF.Abs(hpL.X), MathF.Abs(hpL.Y)), MathF.Abs(hpL.Z)); float e2 = Cl(1f - edge / 0.022f);
        var Rf = 2f * Nv.Z * Nv - Vector3.UnitZ;
        float win = Cl((0.16f - MathF.Abs(Rf.X + 0.45f)) / 0.04f) * Cl((0.10f - MathF.Abs(Rf.Y - 0.55f)) / 0.04f) * (0.6f + 0.4f * Cl(Gem3D.Noise3(new Vector3(P.X * 5f, P.Y * 5f, MathF.Sin(pa) * 1.5f))));
        float thick = Cl((tF - tN) / 0.9f);
        var c = Vector3.Lerp(new Vector3(0.50f, 0.76f, 1f), Deep, thick * 0.85f) * (0.35f + 0.45f * MathF.Max(0, Vector3.Dot(Nv, LdI)));
        // cristal interno girando ao contrário, visto pelas faces
        var Pi = P - new Vector2(Nv.X, Nv.Y) * 0.05f; var Mi2 = Matrix4x4.CreateRotationY(-pa / 2f) * Matrix4x4.CreateRotationX(-0.5f);
        if (OctaHit(Pi, Vector3.Zero, 0.20f, Mi2, out _, out _, out _, out var h2)) { float ed2 = MathF.Min(MathF.Min(MathF.Abs(h2.X), MathF.Abs(h2.Y)), MathF.Abs(h2.Z)); c = Vector3.Lerp(c, Ice * 1.1f, 0.5f); c += IceHot * Cl(1f - ed2 / 0.015f) * 0.9f; }
        // fraturas internas
        Matrix4x4.Invert(M, out var Minv); var ro = Vector3.Transform(new Vector3(P.X, P.Y, 2f), Minv); var rd = Vector3.TransformNormal(new Vector3(0, 0, -1), Minv);
        float fr = 0;
        for (int s2 = 0; s2 < 10; s2++)
        {
            var pp = ro + rd * (tN + (tF - tN) * (s2 + 0.5f) / 10f);
            for (int k = 0; k < 3; k++)
            {
                var nk = Vector3.Normalize(new Vector3(H(k * 5 + 1) - 0.5f, H(k * 5 + 2) - 0.5f, H(k * 5 + 3) - 0.5f)); float dd = MathF.Abs(Vector3.Dot(pp, nk) - (H(k * 5 + 4) - 0.5f) * 0.3f);
                float mask = Cl((Gem3D.Noise3(pp * 6f + new Vector3(k * 3, 0, 0)) - 0.45f) * 5f); fr += MathF.Exp(-dd / 0.006f) * mask * 0.25f;
            }
        }
        c += new Vector3(0.85f, 0.95f, 1f) * Cl(fr);
        float an = MathF.Atan2(P.Y, P.X); float core = MathF.Exp(-Sq(r / 0.06f)) + MathF.Pow(MathF.Abs(MathF.Cos(3f * (an + pa / 4f))), 40f) * MathF.Exp(-r / 0.12f) * 0.6f;
        c += IceHot * core * 0.65f * (0.8f + 0.2f * MathF.Sin(pa * 4f));
        float frost = Cl((Gem3D.Noise3(hpL * 22f) - 0.35f) * 3f) * MathF.Exp(-edge / 0.07f); c = Vector3.Lerp(c, new Vector3(0.90f, 0.96f, 1f), frost * 0.55f);
        var fire = Hue(hpL.X * 1.5f + hpL.Y * 2f - ph * 2f); c += Vector3.Lerp(IceHot, fire, 0.55f) * e2 * 0.9f;   // arestas de prisma
        c = Vector3.Lerp(c, IceHot, win * 0.40f);
        return (c, 0.93f);
    }, 3);
    /// <summary>Satélite: octaedro pequeno girando (quadro k de frames, 1/4 de volta no total).</summary>
    internal static float[] Satellite(int n, int k, int frames) => Paint(n, P =>
    {
        var Ms = Matrix4x4.CreateRotationY(k / (float)frames * MathF.Tau / 4f) * Matrix4x4.CreateRotationX(0.5f);
        if (!OctaHit(P, Vector3.Zero, 0.80f, Ms, out _, out _, out var nW, out _)) return (Vector3.Zero, 0);
        var Rf = 2f * nW.Z * nW - Vector3.UnitZ; float win = Cl((0.3f - MathF.Abs(Rf.X + 0.45f)) / 0.05f) * Cl((0.25f - MathF.Abs(Rf.Y - 0.55f)) / 0.05f);
        return (Vector3.Lerp(Ice, IceHot, 0.3f + 0.5f * MathF.Max(0, Vector3.Dot(nW, LdI))) + IceHot * win * 0.8f, 0.95f);
    }, 3);
    /// <summary>Cristal partido em oito pedaços (octantes) afastados e girando; sh = afastamento.</summary>
    internal static float[] Pieces(int n, float sh) => Paint(n, P =>
    {
        var M = CrysM(0f); const float S = CrysS; float bestT = 9f; Vector3 bc = Vector3.Zero; bool any = false;
        for (int sx = -1; sx <= 1; sx += 2) for (int sy = -1; sy <= 1; sy += 2) for (int sz = -1; sz <= 1; sz += 2)
        {
            var od = new Vector3(sx, sy, sz) / MathF.Sqrt(3f);
            var Mp = Matrix4x4.CreateFromAxisAngle(od, sh * 5f * (sx * sy > 0 ? 1 : -1)) * Matrix4x4.CreateTranslation(od * sh) * M;
            Matrix4x4.Invert(Mp, out var Mi); var ro = Vector3.Transform(new Vector3(P.X, P.Y, 2f), Mi); var rd = Vector3.Normalize(Vector3.TransformNormal(new Vector3(0, 0, -1), Mi));
            var pl = new (Vector3 n, float d)[] { (od, S / MathF.Sqrt(3f)), (new Vector3(-sx, 0, 0), 0), (new Vector3(0, -sy, 0), 0), (new Vector3(0, 0, -sz), 0) };
            float tN = -9f, tF = 9f; int fi = -1; bool ok = true;
            for (int i = 0; i < 4; i++)
            {
                float dn = Vector3.Dot(rd, pl[i].n); float dist = pl[i].d - Vector3.Dot(ro, pl[i].n);
                if (MathF.Abs(dn) < 1e-6f) { if (dist < 0) { ok = false; break; } continue; }
                float t = dist / dn; if (dn < 0) { if (t > tN) { tN = t; fi = i; } } else { if (t < tF) tF = t; }
            }
            if (!ok || tN >= tF || tN >= bestT) continue;
            bestT = tN; any = true; var nW = Vector3.Normalize(Vector3.TransformNormal(pl[fi].n, Mp)); var hp = ro + rd * tN;
            float ndl = MathF.Max(0, Vector3.Dot(nW, LdI));
            if (fi == 0) { float edge = MathF.Min(MathF.Min(MathF.Abs(hp.X), MathF.Abs(hp.Y)), MathF.Abs(hp.Z)); bc = Vector3.Lerp(new Vector3(0.5f, 0.76f, 1f), Deep, 0.5f) * (0.35f + 0.5f * ndl) + IceHot * Cl(1f - edge / 0.02f) * 0.8f + Hue(hp.X * 2f + hp.Y * 2f) * Cl(1f - edge / 0.02f) * 0.3f; }
            else bc = Vector3.Lerp(new Vector3(0.30f, 0.52f, 0.80f), new Vector3(0.70f, 0.88f, 1f), 0.3f + 0.6f * ndl);   // face de corte: gelo limpo
        }
        return any ? (bc, 0.95f) : (Vector3.Zero, 0f);
    }, 3);
    internal static float[] Ring(int n, Vector3 c) => Paint(n, P =>
    {
        float r = P.Length(); return (c, MathF.Exp(-Sq((r - 0.85f) / 0.04f)) + MathF.Exp(-Sq((r - 0.85f) / 0.12f)) * 0.3f);
    });
}

/// <summary>Montagem em tempo real das três joias "cósmicas".</summary>
internal sealed partial class GemStyle
{
    public bool Cosmic;
    /// <summary>Abate escolhido no jogo. Sangue: 0 eclipse total, 1 chuva (gotas), 2 chuva (fluxo). Corrompida: 0 micélio, 1 impacto.</summary>
    internal static int BloodKill, CorrKill;

    // comuns
    public int CGlowW = -1, CGlowR = -1, CGlowG = -1, CGlowL = -1;   // brilhos: branco, vermelho, verde, lilás
    // Sangue
    public int[] CEcl = Array.Empty<int>(), CBatX = Array.Empty<int>();
    public int CMoon = -1, CBHalo = -1, CFlare = -1, CStars = -1, CDrop = -1, CBall = -1;
    // Corrompida
    public int[] CPlanet = Array.Empty<int>(), CHaze = Array.Empty<int>(), CHypha = Array.Empty<int>(), CWave = Array.Empty<int>();
    public int CAtmo = -1, CChunk = -1;
    // Gelo
    public int[] CCrysB = Array.Empty<int>(), CCrys = Array.Empty<int>(), CCrysF = Array.Empty<int>(), CSat = Array.Empty<int>(), CPieces = Array.Empty<int>();
    public int CRing = -1;

    // Tamanho (em botões) de cada textura principal na barra.
    const float WEcl = 2.15f, WPl = 2.35f, WIce = 2.0f;

    // fase acumulada (sem saltos quando a velocidade muda ao ativar/desativar)
    float _cT = float.NaN, _cPh, _cBatPh, _cPart;
    float _absorbPh = float.NaN;
    internal void ResetCosmicClock() { _cT = float.NaN; _cPh = _cBatPh = _cPart = 0f; _absorbPh = float.NaN; }   // fase do planeta no momento do abate (para o bloco acompanhar a rotação)

    internal static void BuildCosmic(GemStyle g, int kind, int S)
    {
        g.Cosmic = true; g.EnergyOrb = true;
        string K(string s) => kind + "_" + s;
        g.CGlowW = g.Add(64, Cosmos.Cached(K("gw"), 64, () => Cosmos.Glow(64, new Vector3(1f, 1f, 1f), new Vector3(0.9f, 0.95f, 1f), 0.25f)));
        g.CGlowR = g.Add(64, Cosmos.Cached(K("gr"), 64, () => Cosmos.Glow(64, new Vector3(1f, 0.85f, 0.88f), new Vector3(0.95f, 0.12f, 0.25f), 0.22f)));
        if (kind == GemArt.Sangue)
        {
            const int n = 192;
            g.CEcl = new int[24];
            for (int i = 0; i < 24; i++) { float ph = i / 24f; g.CEcl[i] = g.Add(n, Cosmos.Cached(K("ecl" + i), n, () => Cosmos.Eclipse(n, ph))); }
            g.CMoon = g.Add(n, Cosmos.Cached(K("moon"), n, () => Cosmos.MoonLit(n)));
            g.CBHalo = g.Add(128, Cosmos.Cached(K("halo"), 128, () => Cosmos.BloodHalo(128)));
            g.CFlare = g.Add(96, Cosmos.Cached(K("flare"), 96, () => Cosmos.Flare(96)));
            g.CStars = g.Add(n, Cosmos.Cached(K("stars"), n, () => Cosmos.Stars(n)));
            g.CBatX = new int[8];
            for (int i = 0; i < 8; i++) { float fl = -1f + 2f * i / 7f; g.CBatX[i] = g.Add(64, Cosmos.Cached(K("bat" + i), 64, () => Cosmos.Bat(64, fl))); }
            g.CDrop = g.Add(64, Cosmos.Cached(K("drop"), 64, () => Cosmos.BloodDrop(64)));
            g.CBall = g.Add(48, Cosmos.Cached(K("ball"), 48, () => Cosmos.BloodBall(48)));
        }
        else if (kind == GemArt.Corrompida)
        {
            const int n = 160;
            g.CGlowG = g.Add(64, Cosmos.Cached(K("gg"), 64, () => Cosmos.Glow(64, new Vector3(0.85f, 1f, 0.7f), new Vector3(0.45f, 1f, 0.25f), 0.25f)));
            g.CGlowL = g.Add(64, Cosmos.Cached(K("gl"), 64, () => Cosmos.Glow(64, new Vector3(0.94f, 0.85f, 1f), new Vector3(0.70f, 0.36f, 1f), 0.25f)));
            Cosmos.PlanetMap? map = null; object lk = new();
            Cosmos.PlanetMap Map() { lock (lk) return map ??= Cosmos.BuildMap(0.75f); }   // só monta o mapa se algum quadro não estiver no cache
            g.CPlanet = new int[96];
            for (int i = 0; i < 96; i++) { float ph = i / 96f; g.CPlanet[i] = g.Add(n, Cosmos.Cached(K("pl" + i), n, () => Cosmos.Planet(Map(), n, ph))); }
            map = null;
            g.CHaze = new int[32];
            for (int i = 0; i < 32; i++) { float ph = i / 32f; g.CHaze[i] = g.Add(128, Cosmos.Cached(K("hz" + i), 128, () => Cosmos.Haze(128, ph))); }
            g.CAtmo = g.Add(128, Cosmos.Cached(K("atmo"), 128, () => Cosmos.Atmo(128)));
            g.CHypha = new int[6];
            for (int i = 0; i < 6; i++) { int k = i; g.CHypha[i] = g.Add(96, Cosmos.Cached(K("hy" + i), 96, () => Cosmos.Hypha(96, k, 6))); }
            g.CChunk = g.Add(64, Cosmos.Cached(K("chunk"), 64, () => Cosmos.Chunk(64)));
            g.CWave = new int[12];
            for (int i = 0; i < 12; i++) { float kt = i / 11f; g.CWave[i] = g.Add(128, Cosmos.Cached(K("wv" + i), 128, () => Cosmos.Wave(128, kt))); }
        }
        else if (kind == GemArt.Gelo)
        {
            const int n = 160;
            g.CCrysB = new int[32]; g.CCrys = new int[32]; g.CCrysF = new int[32];
            for (int i = 0; i < 32; i++)
            {
                float ph = i / 32f;
                g.CCrysB[i] = g.Add(n, Cosmos.Cached(K("cb" + i), n, () => Cosmos.Crystal(n, ph, 0)));
                g.CCrys[i] = g.Add(n, Cosmos.Cached(K("cc" + i), n, () => Cosmos.Crystal(n, ph, 1)));
                g.CCrysF[i] = g.Add(n, Cosmos.Cached(K("cf" + i), n, () => Cosmos.Crystal(n, ph, 2)));
            }
            g.CSat = new int[12];
            for (int i = 0; i < 12; i++) { int k = i; g.CSat[i] = g.Add(48, Cosmos.Cached(K("sat" + i), 48, () => Cosmos.Satellite(48, k, 12))); }
            g.CPieces = new int[12];
            for (int i = 0; i < 12; i++) { float sh = 0.13f * i / 11f; g.CPieces[i] = g.Add(n, Cosmos.Cached(K("pc" + i), n, () => Cosmos.Pieces(n, sh))); }
            g.CRing = g.Add(128, Cosmos.Cached(K("ring"), 128, () => Cosmos.Ring(128, new Vector3(0.92f, 0.98f, 1f))));
        }
    }

    /// <summary>Desenha um loop de quadros misturando dois vizinhos (sem saltos).</summary>
    static void Loop(int[] fr, float ph, float x, float y, float w, float a, List<Spr> o)
    {
        if (fr.Length == 0 || a <= 0.001f) return;
        ph -= MathF.Floor(ph); float f = ph * fr.Length; int i0 = (int)f % fr.Length, i1 = (i0 + 1) % fr.Length; float u = f - MathF.Floor(f);
        o.Add(new Spr(fr[i0], x, y, w, w, 0, a));
        o.Add(new Spr(fr[i1], x, y, w, w, 0, a * u));
    }
    static float Deg(float rad) => rad * 57.29578f;

    void CosmicFrame(float e, float t, int level, float flash, List<Spr> o)
    {
        float dt = float.IsNaN(_cT) ? 0f : Math.Clamp(t - _cT, 0f, 0.1f); _cT = t;
        bool leg = level >= Lendaria;
        float a = KillAge;   // segundos desde que o abate foi absorvido
        switch (Kind)
        {
            case GemArt.Sangue: BloodFrame(e, t, dt, leg, a, o); break;
            case GemArt.Corrompida: CorrFrame(e, t, dt, leg, a, o); break;
            case GemArt.Gelo: IceFrame(e, t, dt, leg, a, o); break;
        }
        if (flash > 0.001f)
        {
            float gf = 1f + (1f - flash) * 1.2f;
            o.Add(new Spr(CGlowW, 0, 0, 2.2f * gf, 2.2f * gf, 0, flash * 0.8f));
        }
    }

    // ───────── Sangue ─────────
    // Rotas dos 5 morcegos: (fase, voltas, inclinação, achatamento, raio, variação, freq. do raio, altura, deriva, freq. da deriva, batidas)
    static readonly (float o, int turns, float tilt, float sq, float rad, float ra, int rm, float hy, float va, int vm, int flapN)[] Bats =
    {
        (0.00f,  1, -0.30f, 0.22f, 0.68f, 0.06f, 2,  0.00f, 0.08f, 1, 11),
        (0.31f,  1,  1.15f, 0.30f, 0.62f, 0.10f, 3, -0.05f, 0.05f, 2, 13),
        (0.55f, -1,  0.25f, 0.35f, 0.70f, 0.07f, 1, -0.22f, 0.10f, 1, 12),
        (0.12f,  2, -0.75f, 0.18f, 0.58f, 0.12f, 3,  0.06f, 0.06f, 3, 16),
        (0.78f, -1,  0.60f, 0.45f, 0.74f, 0.08f, 2, -0.12f, 0.12f, 2, 12),
    };
    void DrawBats(float ph, float alpha, bool front, List<Spr> o)
    {
        float k = WEcl * 0.5f;   // coordenadas da textura (-1..1) → botões
        for (int i = 0; i < Bats.Length; i++)
        {
            var B = Bats[i];
            float th = (ph * B.turns + B.o) * MathF.Tau; float z = MathF.Sin(th); if ((z > 0) != front) continue;
            float rr = B.rad + B.ra * MathF.Sin(B.rm * th + B.o * 7f);
            var q = new Vector2(MathF.Cos(th) * rr, MathF.Sin(th) * B.sq);
            float tc = MathF.Cos(B.tilt), ts = MathF.Sin(B.tilt);
            var c = new Vector2(q.X * tc - q.Y * ts, q.X * ts + q.Y * tc) + new Vector2(0f, B.hy + B.va * MathF.Sin((ph * B.vm + B.o * 3f) * MathF.Tau)) + Cosmos.EclC;
            float sz = 0.12f + 0.03f * z;
            float fp = (ph * B.flapN + B.o * 5f) % 1f; if (fp < 0) fp += 1f;
            float flap = fp < 0.35f ? 1f - 2f * (fp / 0.35f) : -1f + 2f * ((fp - 0.35f) / 0.65f); flap = MathF.Sin(flap * MathF.PI * 0.5f);   // desce rápido, sobe devagar
            float bank = -MathF.Cos(th) * 0.35f * B.turns + 0.09f * MathF.Cos((ph * B.vm + B.o * 3f) * MathF.Tau);
            int fi = Math.Clamp((int)MathF.Round((flap * 0.5f + 0.5f) * (CBatX.Length - 1)), 0, CBatX.Length - 1);
            float w = 2f * sz / Cosmos.BatScale * k;
            o.Add(new Spr(CBatX[fi], c.X * k, c.Y * k, w, w, Deg(bank), alpha * (front ? 1f : 0.75f)));
        }
    }
    void BloodFrame(float e, float t, float dt, bool leg, float a, List<Spr> o)
    {
        _cPh += dt * (0.30f + 0.40f * e);         // coroa
        _cBatPh += dt * (0.125f + 0.125f * e);    // morcegos: uma volta a cada 8 s (4 s ativa)
        float b = Heart(t, e);
        float k = WEcl * 0.5f;
        int mode = BloodKill;
        bool absorbing = a < KillAbsorbLen;
        // abate "eclipse total": coroa explode depois que a gota some atrás da lua
        float boost = absorbing && mode == 0 && a > 0.25f ? MathF.Exp(-(a - 0.25f) / 0.5f) : 0f;
        float rain = absorbing && mode != 0 ? Cosmos.Cl(a / 0.4f) * Cosmos.Cl((KillAbsorbLen - a) / 0.5f) : 0f;   // coroa avermelhando com a chuva
        if (leg) o.Add(new Spr(CStars, 0, 0, WEcl, WEcl, 0, 0.5f + 0.5f * e));
        o.Add(new Spr(CBHalo, Cosmos.EclC.X * k, Cosmos.EclC.Y * k, WEcl * 1.05f, WEcl * 1.05f, 0, (0.35f + 0.45f * e) * (0.75f + 0.25f * b) + 0.6f * boost + 0.4f * rain));
        DrawBats(_cBatPh, 0.35f + 0.65f * e, false, o);
        if (boost > 0.01f) Loop(CEcl, _cPh, 0, 0, WEcl * (1f + 0.35f * boost), 0.85f * boost, o);   // raios longos atrás
        Loop(CEcl, _cPh, 0, 0, WEcl, 0.25f + 0.75f * e, o);
        float pulse = 0.45f * b * e + 0.5f * rain * MathF.Max(0f, MathF.Sin(a * 9f));
        Loop(CEcl, _cPh, 0, 0, WEcl * 1.04f, pulse, o);
        o.Add(new Spr(CMoon, 0, 0, WEcl, WEcl, 0, 1f - 0.92f * e));
        // anel de diamante: some quando a gota passa atrás da lua e volta num clarão
        float bx = (MathF.Cos(2.25f) * Cosmos.EclR0 + Cosmos.EclC.X) * k, by = (MathF.Sin(2.25f) * Cosmos.EclR0 + Cosmos.EclC.Y) * k;
        float fa = 0.3f + 0.7f * e, fs = (0.30f + 0.12f * b) * (0.4f + 0.6f * e);
        if (absorbing && mode == 0) { if (a < 0.25f) fa = 0f; else fs += 0.9f * MathF.Exp(-(a - 0.25f) / 0.12f); }
        o.Add(new Spr(CFlare, bx, by, WEcl * fs, WEcl * fs, 0, fa));
        if (absorbing && mode != 0) BloodRain(a, mode == 2, k, o);
        DrawBats(_cBatPh, 0.35f + 0.65f * e, true, o);
    }
    /// <summary>Chuva de sangue: a essência estoura acima do eclipse e cai na coroa (gotas grandes ou três filetes).</summary>
    void BloodRain(float a, bool stream, float k, List<Spr> o)
    {
        var top = new Vector2(0.02f, 0.86f) + Cosmos.EclC; const float R0 = Cosmos.EclR0;
        float f = a * 24f;   // quadros a partir do estouro
        if (f < 4f) { float tq = f / 4f; o.Add(new Spr(CGlowR, top.X * k, top.Y * k, (0.10f + 0.5f * tq) * k, (0.10f + 0.5f * tq) * k, 0, 1f - tq)); }
        if (!stream)
        {
            for (int i = 0; i < 7; i++)
            {
                float ang = MathF.PI * 0.5f + (i - 3f) / 3f * 0.95f; var hit = new Vector2(MathF.Cos(ang), MathF.Sin(ang)) * (R0 + 0.01f) + Cosmos.EclC;
                float t0 = (i * 5) % 4, t1 = t0 + 9f + 3f * Cosmos.H(i);
                if (f < t0 || f > t1 + 6) continue;
                if (f <= t1)
                {
                    float u = (f - t0) / (t1 - t0); var st = top + new Vector2((Cosmos.H(i + 3) - 0.5f) * 0.3f, 0.03f * Cosmos.H(i));
                    var c = Vector2.Lerp(st, hit, u * u); var v = hit - st;
                    float rad = 0.036f + 0.012f * Cosmos.H(i + 5); float w = rad * 2f / 0.84f * k;   // a cabeça da gota ocupa 0,84 da textura
                    o.Add(new Spr(CDrop, c.X * k, c.Y * k, w, w * (1f + 0.6f * u), Deg(MathF.Atan2(v.Y, v.X)) + 90f, 1f));
                }
                else
                {
                    float u = (f - t1) / 6f; var nrm = Vector2.Normalize(hit - Cosmos.EclC); var tg = new Vector2(-nrm.Y, nrm.X);
                    for (int q = 0; q < 5; q++)
                    {
                        var sp = hit + (nrm * 0.12f + tg * (q - 2) * 0.07f) * u - nrm * 0.10f * u * u;
                        o.Add(new Spr(CGlowR, sp.X * k, sp.Y * k, 0.05f * k, 0.05f * k, 0, 1f - u));
                    }
                }
            }
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            float ang = MathF.PI * 0.5f + (i - 1) * 0.75f; var hit = new Vector2(MathF.Cos(ang), MathF.Sin(ang)) * (R0 + 0.01f) + Cosmos.EclC;
            float head = Cosmos.Cl((f - 1f) / 7f), tail = Cosmos.Cl((f - 16f) / 8f); if (head <= 0 || tail >= 1) continue;
            var ctrl = new Vector2(hit.X * 1.25f, top.Y + 0.02f);   // sai para o lado e cai
            for (int s = 0; s <= 30; s++)
            {
                float u = s / 30f; if (u > head || u < tail) continue;
                var c = (1 - u) * (1 - u) * top + 2 * (1 - u) * u * ctrl + u * u * hit;
                float w = (0.026f * (0.75f + 0.25f * MathF.Sin(u * 20f - f * 0.9f)) * (1f - 0.35f * u) + 0.010f) * 4.0f * k;
                o.Add(new Spr(CBall, c.X * k, c.Y * k, w, w, 0, 1f));
            }
            if (head >= 1f && tail < 1f)
            {
                var nrm = Vector2.Normalize(hit - Cosmos.EclC); var tg = new Vector2(-nrm.Y, nrm.X);
                for (int q = 0; q < 4; q++)
                {
                    float u = (f * 0.35f + q * 0.25f) % 1f; var sp = hit + (nrm * 0.10f + tg * (q - 1.5f) * 0.06f) * u - nrm * 0.08f * u * u;
                    o.Add(new Spr(CGlowR, sp.X * k, sp.Y * k, 0.05f * k, 0.05f * k, 0, (1f - u) * (1f - tail)));
                }
            }
        }
    }

    // ───────── Corrompida ─────────
    void CorrFrame(float e, float t, float dt, bool leg, float a, List<Spr> o)
    {
        _cPh += dt * (1f / 18f + e / 30f);     // planeta: uma volta a cada ~18 s (~11 s ativo)
        _cPart += dt * (0.5f + 0.4f * e);      // esporos e respingos
        float k = WPl * 0.5f;
        bool absorbing = a < KillAbsorbLen;
        if (!absorbing) _absorbPh = float.NaN; else if (float.IsNaN(_absorbPh)) _absorbPh = _cPh;
        float green = absorbing && CorrKill == 0 ? MathF.Exp(-a / 0.35f) * Cosmos.Cl(a / 0.08f) : 0f;   // micélio: o planeta pisca verde
        o.Add(new Spr(CAtmo, 0, 0, WPl, WPl, 0, 0.45f + 0.4f * e + (leg ? 0.15f : 0f) + 0.5f * green));
        Loop(CPlanet, _cPh, 0, 0, WPl, 1f, o);
        if (green > 0.01f) o.Add(new Spr(CGlowG, 0, 0, Cosmos.PR0 * 2.3f * k, Cosmos.PR0 * 2.3f * k, 0, 0.55f * green));
        Loop(CHaze, _cPh, 0, 0, WPl * 1.0f, 0.9f, o);
        // esporos verdes subindo e respingos lilás das erupções
        float pa = 0.35f + 0.45f * e + (leg ? 0.2f : 0f);
        int nSp = leg ? 18 : e > 0.01f ? 12 : 6;
        for (int i = 0; i < nSp; i++)
        {
            float u = (_cPart * 0.5f + Cosmos.H(i * 5 + 1)) % 1f; float an = Cosmos.H(i * 5 + 2) * MathF.Tau;
            var c = new Vector2(MathF.Cos(an), MathF.Sin(an)) * (0.62f + 0.30f * u) + new Vector2(0.03f * MathF.Sin(u * 8f + i), 0.08f * u);
            float s = (0.012f + 0.008f * Cosmos.H(i * 5 + 3)) * 6f * k;
            o.Add(new Spr(CGlowG, c.X * k, c.Y * k, s, s, 0, pa * MathF.Sin(u * MathF.PI)));
        }
        int nEr = leg ? 16 : e > 0.01f ? 10 : 5;   // encaixada: menos partículas
        for (int i = 0; i < nEr; i++)
        {
            float an = ErSrc[i % 4] + (Cosmos.H(i * 3 + 1) - 0.5f) * 0.25f; float u = (_cPart * (0.33f + 0.33f * (i % 2)) + Cosmos.H(i * 3 + 2)) % 1f;
            var dir = new Vector2(MathF.Cos(an), MathF.Sin(an));
            var c = dir * 0.58f + dir * (0.30f + 0.25f * Cosmos.H(i * 3 + 3)) * u + new Vector2(0, -0.45f * u * u);
            float s = (0.012f + 0.010f * Cosmos.H(i * 3 + 4) * (1f - u)) * 6f * k;
            o.Add(new Spr(CGlowL, c.X * k, c.Y * k, s, s, 0, pa * MathF.Sin(u * MathF.PI)));
        }
        if (absorbing && CorrKill == 1) CorrImpact(a, k, o);
    }
    static readonly float[] ErSrc = { 2.0f, 3.6f, 5.3f, 0.7f };
    void CorrImpact(float a, float k, List<Spr> o)
    {
        var I = new Vector2(Cosmos.Impact.X, Cosmos.Impact.Y) * Cosmos.PR0 * 1.02f;
        float kt = Cosmos.Cl(a / 1.1f);
        // clarão
        float fl = MathF.Exp(-a / 0.12f);
        o.Add(new Spr(CGlowL, I.X * k, I.Y * k, (0.15f + 0.6f * a) * k * 2f, (0.15f + 0.6f * a) * k * 2f, 0, fl));
        // onda verde correndo pela superfície
        if (kt < 1f) { int wi = Math.Min(CWave.Length - 1, (int)(kt * CWave.Length)); o.Add(new Spr(CWave[wi], 0, 0, WPl, WPl, 0, 1f - Cosmos.Cl((kt - 0.7f) / 0.3f))); }
        // bloco de crosta erguido, acompanhando a rotação do planeta
        float d = (_cPh - _absorbPh) * MathF.Tau; var v = Cosmos.Impact;
        float x = v.X * MathF.Cos(d) - v.Z * MathF.Sin(d), z = v.X * MathF.Sin(d) + v.Z * MathF.Cos(d);
        if (z > 0.05f)
        {
            float rise = Cosmos.EaseBack(a / 0.45f) * (1f - Cosmos.Cl((a - 0.9f) / 0.5f));
            var p = new Vector2(x, v.Y) * Cosmos.PR0 * 1.02f;
            float w = 0.30f * k * 2f * (0.55f + 0.45f * z);
            o.Add(new Spr(CChunk, p.X * k, (p.Y + 0.04f * rise) * k, w, w * (0.55f + 0.45f * rise), 0, Cosmos.Cl(rise * 1.5f) * Cosmos.Cl(z * 4f)));
        }
        // respingos lilás
        var nrm = Vector2.Normalize(I); var tg = new Vector2(-nrm.Y, nrm.X);
        for (int i = 0; i < 14; i++)
        {
            float sp = 0.25f + 0.35f * Cosmos.H(i * 3 + 1), side = (Cosmos.H(i * 3 + 2) - 0.5f) * 1.4f; float tt = a * 1.4f; if (tt > 1.1f) continue;
            var c = I + (nrm * sp + tg * side * sp * 0.6f) * tt - nrm * 0.55f * tt * tt;
            float s = (0.010f + 0.010f * Cosmos.H(i * 3 + 3)) * 6f * k;
            o.Add(new Spr(CGlowL, c.X * k, c.Y * k, s, s, 0, Cosmos.Cl(1f - tt / 1.1f)));
        }
    }

    // ───────── Gelo ─────────
    void IceFrame(float e, float t, float dt, bool leg, float a, List<Spr> o)
    {
        _cPh += dt * (0.125f + 0.175f * e);   // um loop (1/4 de volta) a cada 8 s, ~3,3 s ativo
        _cPart += dt * 2.5f;
        float k = WIce * 0.5f;
        bool absorbing = a < KillAbsorbLen;
        // estilhaçar: o cristal se parte (0,05–0,30 s), fica aberto, volta (0,70–1,05 s) e pulsa maior
        float sh = 0f, sc = 1f, flashW = 0f;
        if (absorbing)
        {
            float f = a * 24f;
            sh = f < 1 ? 0f : f < 7 ? 0.13f * (1f - Cosmos.Sq(1f - (f - 1) / 6f)) : f < 17 ? 0.13f : f < 25 ? 0.13f * (1f - Cosmos.Sq((f - 17) / 8f)) : 0f;
            if (f >= 25 && f < 37) sc = 1f + 0.15f * MathF.Sin((f - 25) / 12f * MathF.PI) * MathF.Exp(-(f - 25) / 8f);
            flashW = MathF.Exp(-a / 0.12f) + (f >= 24 && f < 30 ? 0.6f * (1f - (f - 24) / 6f) : 0f);
        }
        float envA = 0.4f + 0.6f * e;
        Loop(CCrysB, _cPh, 0, 0, WIce, envA, o);
        DrawSats(leg ? 4 : 3, false, k, o);
        if (sh > 0.001f)
        {
            int pi = Math.Clamp((int)MathF.Round(sh / 0.13f * (CPieces.Length - 1)), 0, CPieces.Length - 1);
            o.Add(new Spr(CPieces[pi], 0, 0, WIce, WIce, 0, 1f));
        }
        else Loop(CCrys, _cPh, 0, 0, WIce * sc, 1f, o);
        o.Add(new Spr(CGlowW, 0, 0, 0.55f * k * 2f, 0.55f * k * 2f, 0, 0.15f + 0.35f * e));   // núcleo aceso quando ativa
        DrawSats(leg ? 4 : 3, true, k, o);
        Loop(CCrysF, _cPh, 0, 0, WIce, envA, o);
        if (flashW > 0.01f) o.Add(new Spr(CGlowW, 0, 0, 1.2f * k * 2f, 1.2f * k * 2f, 0, Math.Min(1f, flashW)));
        if (absorbing && a * 24f >= 24f && a * 24f < 34f) { float q = (a * 24f - 24f) / 10f; float r = (0.3f + 0.5f * q) * k * 2f / 0.85f; o.Add(new Spr(CRing, 0, 0, r, r, 0, (1f - q) * 0.8f)); }
    }
    /// <summary>Satélites (octaedros pequenos) em órbita inclinada; os de trás antes do cristal, os da frente depois.</summary>
    void DrawSats(int nS, bool front, float k, List<Spr> o)
    {
        float ph = _cPh;
        for (int i = 0; i < nS; i++)
        {
            float th = (ph + i / (float)nS) * MathF.Tau; float z = MathF.Sin(th); if ((z > 0) != front) continue;
            const float tilt = 0.30f;
            var q = new Vector2(MathF.Cos(th) * 0.74f, MathF.Sin(th) * 0.16f);
            var c = new Vector2(q.X * MathF.Cos(tilt) - q.Y * MathF.Sin(tilt), q.X * MathF.Sin(tilt) + q.Y * MathF.Cos(tilt));
            float s = (0.085f + 0.015f * z) / 0.80f * 2f * k;
            float sp = _cPart * (i % 2 == 0 ? 1f : -1f) + i * 0.37f; sp -= MathF.Floor(sp);
            int fi = (int)(sp * CSat.Length) % CSat.Length;
            o.Add(new Spr(CSat[fi], c.X * k, c.Y * k, s, s, 0, front ? 1f : 0.6f));
        }
    }

    // ───────── abates (voo do alvo até a joia), em pixels do canvas ─────────
    float CosmicArrive => Kind switch
    {
        GemArt.Sangue => BloodKill == 0 ? 0.8f : 0.7f,
        GemArt.Corrompida => CorrKill == 0 ? 1.35f : 0.8f,
        _ => 0.45f,
    };
    float CosmicAbsorb => Kind switch
    {
        GemArt.Sangue => BloodKill == 0 ? 1.3f : 1.6f,
        GemArt.Corrompida => CorrKill == 0 ? 1.0f : 1.4f,
        _ => 1.5f,
    };

    void CosmicTravel(float p, float t, float fx, float fy, float tx, float ty, float unit0, List<Spr> o)
    {
        float unit = unit0 * Scale;   // a joia é desenhada com Scale; o alvo do voo acompanha
        float A = CosmicArrive;
        float dx = tx - fx, dy = ty - fy, dist = MathF.Max(1f, MathF.Sqrt(dx * dx + dy * dy));
        if (Kind == GemArt.Sangue)
        {
            float k = WEcl * 0.5f * unit;
            float ex = tx, ey = ty;
            if (BloodKill != 0) { ex = tx + (0.02f + Cosmos.EclC.X) * k; ey = ty + (0.86f + Cosmos.EclC.Y) * k; }   // a chuva estoura acima do eclipse
            if (p > A) return;
            float q = p / A, u = BloodKill == 0 ? q * q : 1f - Cosmos.Sq(1f - q);
            float x = fx + (ex - fx) * u, y = fy + (ey - fy) * u;
            float vx = ex - fx, vy = ey - fy;
            float w = unit * (BloodKill == 0 ? 0.30f : 0.38f);
            o.Add(new Spr(CGlowR, x, y, w * 1.8f, w * 1.8f, 0, 0.5f));
            o.Add(new Spr(CDrop, x, y, w, w * (1f + 1.2f * q), Deg(MathF.Atan2(vy, vx)) + 90f, 1f));
            return;
        }
        if (Kind == GemArt.Corrompida)
        {
            float k = WPl * 0.5f * unit;
            if (CorrKill == 1)
            {
                // meteoro lilás caindo no planeta (acelera; o rastro estica com a velocidade)
                if (p > A) return;
                float q = p / A, u = q * q;
                float ix = tx + Cosmos.Impact.X * Cosmos.PR0 * 1.02f * k, iy = ty + Cosmos.Impact.Y * Cosmos.PR0 * 1.02f * k;
                float hx = fx + (ix - fx) * u, hy = fy + (iy - fy) * u;
                float tail = Math.Min(u, 0.06f + 0.30f * q); float sx = fx + (ix - fx) * (u - tail), sy = fy + (iy - fy) * (u - tail);
                float len = MathF.Sqrt((hx - sx) * (hx - sx) + (hy - sy) * (hy - sy)) + unit * 0.2f;
                o.Add(new Spr(CGlowL, (hx + sx) * 0.5f, (hy + sy) * 0.5f, unit * 0.22f, len, Deg(MathF.Atan2(iy - fy, ix - fx)) - 90f, 0.8f));
                o.Add(new Spr(CGlowW, hx, hy, unit * 0.35f, unit * 0.35f, 0, 1f));
                return;
            }
            // micélio: os filamentos saem do planeta, vão até onde o inimigo morreu, agarram a essência e a arrastam de volta
            float nx = dx / dist, ny = dy / dist;   // do alvo para a joia
            float landX = tx - nx * Cosmos.PR0 * k, landY = ty - ny * Cosmos.PR0 * k;
            const float tGrow = 0.35f, tGrab = 0.55f;
            float ex = fx, ey = fy;
            if (p > tGrab) { float q = Cosmos.Cl((p - tGrab) / (A - tGrab)); q = q * q * (3f - 2f * q) * 0.35f + q * q * 0.65f; ex = fx + (landX - fx) * q; ey = fy + (landY - fy) * q; }
            if (p < A)
            {
                float fade = Cosmos.Cl(p / 0.15f);
                float pulse = 1f + 0.15f * MathF.Sin(t * 14f);
                o.Add(new Spr(CGlowR, ex, ey, unit * 0.6f * pulse, unit * 0.6f * pulse, 0, 0.9f * fade));
                o.Add(new Spr(CGlowW, ex, ey, unit * 0.2f, unit * 0.2f, 0, 0.9f * fade));
            }
            if (p > A + 0.05f) return;
            float grow = Cosmos.Cl(p / tGrow); grow = 1f - (1f - grow) * (1f - grow) * (1f - grow);
            float wrap = Cosmos.Cl((p - tGrow) / (tGrab - tGrow));
            float baseAng = MathF.Atan2(-ny, -nx);
            for (int i = 0; i < 3; i++)
            {
                float ra = baseAng + (i - 1) * 0.45f;
                float rx = tx + MathF.Cos(ra) * Cosmos.PR0 * k * 0.97f, ry = ty + MathF.Sin(ra) * Cosmos.PR0 * k * 0.97f;
                // ponta: avança até a essência e se enrola nela
                float wa = i * 2.1f + t * 5f;
                float tipx = ex + MathF.Cos(wa) * unit * 0.14f * wrap, tipy = ey + MathF.Sin(wa) * unit * 0.14f * wrap;
                float px = rx + (tipx - rx) * grow, py = ry + (tipy - ry) * grow;
                float lx = px - rx, ly = py - ry, len = MathF.Sqrt(lx * lx + ly * ly); if (len < 1f) continue;
                // caminho curvo (curva de Bézier) que ondula enquanto avança
                float pxn = -ly / len, pyn = lx / len;
                float bend = len * ((i - 1) * 0.20f + 0.08f * MathF.Sin(i * 2.3f + 0.7f) + 0.06f * MathF.Sin(t * 4f + i));   // abrem em leque
                float cx = (rx + px) * 0.5f + pxn * bend, cy = (ry + py) * 0.5f + pyn * bend;
                // em pedaços: o desenho do filamento se repete ao longo do caminho em vez de esticar
                int nSeg = Math.Clamp((int)(len / (unit * 0.9f)) + 1, 1, 24);
                float qx = rx, qy = ry;
                for (int sgi = 1; sgi <= nSeg; sgi++)
                {
                    float u = sgi / (float)nSeg, iu = 1f - u;
                    float bx = iu * iu * rx + 2f * iu * u * cx + u * u * px, by = iu * iu * ry + 2f * iu * u * cy + u * u * py;
                    float sx = bx - qx, sy = by - qy, sl = MathF.Sqrt(sx * sx + sy * sy); if (sl < 0.5f) { qx = bx; qy = by; continue; }
                    float w = unit * (0.50f - 0.28f * u);
                    int fi = (int)(t * 10f + i * 2 + sgi) % CHypha.Length;
                    o.Add(new Spr(CHypha[fi], (qx + bx) * 0.5f, (qy + by) * 0.5f, w, sl * 1.25f, Deg(MathF.Atan2(sy, sx)) - 90f, 1f));
                    qx = bx; qy = by;
                }
            }
            return;
        }
        // Gelo: projétil vermelho acelerando até o cristal
        if (p > A) return;
        {
            float q = p / A, u = q * q;
            float hx = fx + dx * u, hy = fy + dy * u;
            float tail = Math.Min(u, 0.05f + 0.25f * q); float sx = fx + dx * (u - tail), sy = fy + dy * (u - tail);
            float len = MathF.Sqrt((hx - sx) * (hx - sx) + (hy - sy) * (hy - sy)) + unit * 0.15f;
            o.Add(new Spr(CGlowR, (hx + sx) * 0.5f, (hy + sy) * 0.5f, unit * 0.18f, len, Deg(MathF.Atan2(dy, dx)) - 90f, 0.9f));
            o.Add(new Spr(CGlowW, hx, hy, unit * 0.28f, unit * 0.28f, 0, 1f));
        }
    }
}
