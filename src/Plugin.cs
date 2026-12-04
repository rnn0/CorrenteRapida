using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace CorrenteRapida;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BasePlugin
{
    public const string Guid = "sangria.correnterapida";
    public const string Name = "CorrenteRapida";
    public const string Version = "2.8.1";

    internal static ManualLogSource L = null!;
    internal static Settings S = null!;

    public override void Load()
    {
        L = Log;
        S = new Settings(Config);
        // Texturas pesadas (eclipse, planeta, cristal) geradas uma vez e guardadas aqui.
        Cosmos.CacheDir = System.IO.Path.Combine(Paths.CachePath, "CorrenteRapida");
        AddComponent<QuickBar>();
        ChatCommand.Init();
        Updater.Start();
        L.LogInfo($"{Name} {Version} carregado.");
    }
}

internal sealed class Settings
{
    public readonly ConfigFile File;

    // Ordem igual à janela "Trocar de Corrente".
    public static readonly string[] Titles =
    {
        "CORRENTE GLACIAL", "CORRENTE DO CAOS", "CORRENTE DA TEMPESTADE",
        "CORRENTE CORROMPIDA", "CORRENTE LUMINOSA", "CORRENTE SANGUINEA",
    };
    public static readonly string[] Short = { "GL", "CA", "TE", "CO", "LU", "SA" };
    public static readonly string[] Colors = { "#5FA8E8", "#8A3FD1", "#3E6BFF", "#B04BE0", "#E8C25A", "#C8243A" };

    public readonly ConfigEntry<bool> Enabled;
    public readonly ConfigEntry<string> OpenerPath;
    public readonly ConfigEntry<float> OffsetX;
    public readonly ConfigEntry<float> OffsetY;
    public readonly ConfigEntry<float> ButtonSize;
    public readonly ConfigEntry<float> Spacing;
    public readonly ConfigEntry<bool> AutoSpacing;
    public readonly ConfigEntry<bool> KillFx;
    public readonly ConfigEntry<float> ActiveFps, IdleFps;
    public readonly ConfigEntry<bool> UseCardArt;
    public readonly ConfigEntry<bool> DumpPanel;
    public readonly ConfigEntry<int> LastChain;
    public readonly ConfigEntry<float> MinInterval;
    public readonly ConfigEntry<bool> RightClick;
    public readonly ConfigEntry<bool> ShowProgress;
    public readonly ConfigEntry<int> ForceLevel;
    public readonly ConfigEntry<string> LevelHours;
    public readonly ConfigEntry<float> AfkMinutes;
    public readonly ConfigEntry<string> UpdateMode;
    public readonly ConfigEntry<string> BloodKill, CorrKill, Layout;
    public static readonly string[] Layouts = { "Linha", "Grade" };
    public static readonly string[] BloodKills = { "EclipseTotal", "ChuvaGotas", "ChuvaFluxo" };
    public static readonly string[] BloodKillNames = { "Eclipse total", "Chuva (gotas)", "Chuva (fluxo)" };
    public static readonly string[] CorrKills = { "Micelio", "Impacto" };
    public static readonly string[] CorrKillNames = { "Micélio", "Impacto" };
    /// <summary>Passa a escolha do config para as joias (vale no próximo abate).</summary>
    public void ApplyKills()
    {
        GemStyle.BloodKill = System.Math.Max(0, System.Array.IndexOf(BloodKills, BloodKill.Value));
        GemStyle.CorrKill = System.Math.Max(0, System.Array.IndexOf(CorrKills, CorrKill.Value));
    }

    public Settings(ConfigFile f)
    {
        File = f;
        Enabled = f.Bind("Geral", "Ativado", true, "Mostra a barra de Correntes.");
        OpenerPath = f.Bind("Geral", "CaminhoBotaoAbrir", "",
            "Caminho do botão que abre 'Trocar de Corrente'. É aprendido sozinho: abra a janela uma vez pelo botão normal. Apague para reaprender.");
        OffsetX = f.Bind("Posicao", "DeslocamentoX", 8f, "Distância horizontal da barra em relação ao botão original.");
        OffsetY = f.Bind("Posicao", "DeslocamentoY", 42f, "Distância vertical da barra em relação ao botão original.");
        ButtonSize = f.Bind("Posicao", "TamanhoBotao", 44f, "Tamanho de cada botão (a barra inteira acompanha). Também pela engrenagem ao lado da barra.");
        Spacing = f.Bind("Posicao", "Espacamento", 14f, "Espaço mínimo entre os botões.");
        ActiveFps = f.Bind("Desempenho", "QuadrosJoiaAtiva", 40f, "Quadros por segundo da animação da joia ativa (0 = sem limite).");
        IdleFps = f.Bind("Desempenho", "QuadrosJoiasEncaixadas", 15f, "Quadros por segundo das joias encaixadas (0 = sem limite).");
        KillFx = f.Bind("Visual", "AnimacaoAbate", true, "Quando você abate um inimigo que acertou, o sangue/energia dele voa até a joia ativa e é absorvido.");
        AutoSpacing = f.Bind("Posicao", "EspacoAutomatico", true, "Aumenta o espaço entre os botões o suficiente para a aura de uma joia não ficar em cima da vizinha.");
        UseCardArt = f.Bind("Visual", "UsarArteDasCartas", true, "Usa um recorte da arte de cada Corrente como ícone (depois que a janela for aberta uma vez).");
        LastChain = f.Bind("Geral", "UltimaCorrente", -1, "Última Corrente ativa (salva sozinha; -1 = nenhuma).");
        MinInterval = f.Bind("Geral", "IntervaloMinimo", 1.2f,
            "Segundos mínimos entre duas trocas, para o servidor terminar uma antes da outra.");
        RightClick = f.Bind("Geral", "BotaoDireito", true, "Permite trocar a Corrente clicando com o botão direito também.");
        ShowProgress = f.Bind("Evolucao", "MostrarProgresso", true, "Mostra o anel fino de progresso até o próximo nível em volta de cada bola.");
        ForceLevel = f.Bind("Evolucao", "ForcarNivel", -1,
            "Força um nível em todos os botões para testar o visual: 0 Bruta, 1 Lapidada, 2 Brônzea, 3 Prateada, 4 Dourada, 5 Lustrosa, 6 Radiante, 7 Lendária. -1 = usar o tempo real.");
        LevelHours = f.Bind("Evolucao", "HorasNiveis", "1,2,3,4,5,20,50",
            "Horas de uso para Lapidada, Brônzea, Prateada, Dourada, Lustrosa, Radiante e Lendária (7 valores).");
        // Migração de versões antigas: posição e níveis ainda no padrão antigo passam para o novo.
        var cfgVersion = f.Bind("Interno", "VersaoConfig", 1, "Não altere.");
        if (cfgVersion.Value < 2)
        {
            if (OffsetY.Value == 0f) OffsetY.Value = 42f;
            if (LevelHours.Value.Replace(" ", "") == "5,20,50") LevelHours.Value = "1,2,3,4,5,20,50";
            cfgVersion.Value = 2;
            f.Save();
        }
        if (cfgVersion.Value < 3)
        {
            if (ButtonSize.Value == 34f) ButtonSize.Value = 44f;
            if (Spacing.Value == 4f) Spacing.Value = 14f;
            cfgVersion.Value = 3;
            f.Save();
        }
        AfkMinutes = f.Bind("Evolucao", "MinutosAfk", 5f, "Depois de tantos minutos sem mexer o mouse nem apertar teclas, o tempo para de contar.");
        UpdateMode = f.Bind("Atualizacao", "Modo", "Automatico",
            new ConfigDescription("Automatico: baixa a versão nova do GitHub (conferindo o SHA-256) e aplica na próxima vez que o jogo abrir. " +
                "Avisar: avisa que há versão nova (clique no aviso para instalar). Desligado: não consulta nada.",
                new AcceptableValueList<string>("Automatico", "Avisar", "Desligado")));
        // 2.5.2: a atualização automática passa a ser o padrão (quem estava no padrão antigo "Avisar" muda junto).
        if (cfgVersion.Value < 4)
        {
            if (UpdateMode.Value == "Avisar") UpdateMode.Value = "Automatico";
            cfgVersion.Value = 4;
            f.Save();
        }
        // 2.6.0: só existe o estilo 3D.
        if (cfgVersion.Value < 5)
        {
            cfgVersion.Value = 5;
            f.Save();
        }
        Layout = f.Bind("Posicao", "Disposicao", "Linha",
            new ConfigDescription("Linha: as seis joias numa fila. Grade: três em cima e três embaixo. Também pela engrenagem ao lado da barra.",
                new AcceptableValueList<string>(Layouts)));
        BloodKill = f.Bind("Visual", "AbateSangue", "EclipseTotal",
            new ConfigDescription("Animação de abate da Corrente Sanguínea (também pela engrenagem ao lado da barra).",
                new AcceptableValueList<string>(BloodKills)));
        CorrKill = f.Bind("Visual", "AbateCorrompida", "Micelio",
            new ConfigDescription("Animação de abate da Corrente Corrompida (também pela engrenagem ao lado da barra).",
                new AcceptableValueList<string>(CorrKills)));
        ApplyKills();
        BloodKill.SettingChanged += (_, _) => ApplyKills();
        CorrKill.SettingChanged += (_, _) => ApplyKills();
        DumpPanel = f.Bind("Debug", "SalvarEstruturaDaJanela", true, "Salva a estrutura da janela em BepInEx/config/CorrenteRapida_dump.txt (útil para diagnosticar).");
    }
}
