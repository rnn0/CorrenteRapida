using System;
using HarmonyLib;
using Il2CppInterop.Runtime;
using ProjectM.Network;
using ProjectM.UI;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace CorrenteRapida;

/// <summary>
/// Troca de Corrente pelo comando de chat do servidor (".classe corrente &lt;nome&gt;"), o mesmo que a janela usa
/// por baixo. O comando é enviado sem passar pela caixa de chat, e a resposta do servidor a ele é escondida do chat
/// (fica só no log). O servidor continua validando tudo: classe, recarga e bloqueios.
/// </summary>
internal static class ChatCommand
{
    // Mesma ordem de Settings.Titles.
    static readonly string[] Names = { "glacial", "caos", "tempestade", "corrompida", "luminosa", "sanguínea" };

    static World? _world;
    static EntityQuery _qMe, _qUser, _qChat;
    static World? _qChatWorld;
    static bool _queries;
    static float _hideUntil;
    static int _hideLeft;
    static Harmony? _harmony;
    internal static bool Patched;

    public static void Init()
    {
        try
        {
            _harmony = new Harmony(Plugin.Guid + ".chat");
            var m = AccessTools.Method(typeof(ClientChatSystem), "OnUpdate");
            _harmony.Patch(m, prefix: new HarmonyMethod(typeof(ChatCommand), nameof(BeforeChatUpdate)));
            Patched = true;
        }
        catch (Exception e) { Plugin.L.LogWarning($"[CorrenteRapida] Não consegui esconder as respostas do chat: {e.Message}"); }
    }

    static bool EnsureWorld()
    {
        if (_world != null && _world.IsCreated) return true;
        _world = null; _queries = false;
        foreach (var w in World.s_AllWorlds) if (w.Name == "Client_0") { _world = w; break; }
        return _world != null;
    }

    /// <summary>Envia o comando de troca. Devolve false se ainda não deu (fora do jogo, por exemplo).</summary>
    public static bool Switch(int chain)
    {
        if (chain < 0 || chain >= Names.Length) return false;
        return Send($".classe corrente {Names[chain]}");
    }

    static bool Send(string text)
    {
        if (!EnsureWorld()) return false;
        var em = _world!.EntityManager;
        if (!_queries)
        {
            _qMe = em.CreateEntityQuery(new[] { ComponentType.ReadOnly(Il2CppType.Of<LocalCharacter>()) });
            _qUser = em.CreateEntityQuery(new[] { ComponentType.ReadOnly(Il2CppType.Of<LocalUser>()) });
            _queries = true;
        }
        var chars = _qMe.ToEntityArray(Allocator.Temp);
        var users = _qUser.ToEntityArray(Allocator.Temp);
        try
        {
            if (chars.Length == 0 || users.Length == 0) return false;
            var e = em.CreateEntity(new[]
            {
                ComponentType.ReadWrite(Il2CppType.Of<FromCharacter>()),
                ComponentType.ReadWrite(Il2CppType.Of<NetworkEventType>()),
                ComponentType.ReadWrite(Il2CppType.Of<SendNetworkEventTag>()),
                ComponentType.ReadWrite(Il2CppType.Of<ChatMessageEvent>()),
            });
            em.SetComponentData(e, new FromCharacter { Character = chars[0], User = users[0] });
            em.SetComponentData(e, new NetworkEventType { EventId = NetworkEvents.EventId_ChatMessageEvent, IsAdminEvent = false, IsDebugEvent = false });
            em.SetComponentData(e, new ChatMessageEvent { MessageText = new FixedString512Bytes(text), MessageType = ChatMessageType.Local });
            // Esconde as respostas do servidor que chegarem logo em seguida.
            _hideUntil = Time.unscaledTime + 3f;
            _hideLeft = 2;
            Plugin.L.LogInfo($"[CorrenteRapida] Comando enviado: {text}");
            return true;
        }
        finally { chars.Dispose(); users.Dispose(); }
    }

    /// <summary>
    /// Antes de o chat ler as mensagens novas: some com as respostas de sistema ao nosso comando.
    /// Só nos 3 s seguintes ao envio, só mensagens de sistema que falam de corrente/classe, no máximo 2.
    /// </summary>
    static void BeforeChatUpdate(ClientChatSystem __instance)
    {
        if (_hideLeft <= 0) return;
        try
        {
            if (Time.unscaledTime > _hideUntil) { _hideLeft = 0; return; }
            var em = __instance.EntityManager;
            // Uma consulta só, reaproveitada: criar uma por quadro vazava memória e pesava cada vez mais.
            var w = __instance.World;
            if (_qChatWorld == null || !_qChatWorld.IsCreated || _qChatWorld.Pointer != w.Pointer)
            {
                _qChat = em.CreateEntityQuery(new[] { ComponentType.ReadOnly(Il2CppType.Of<ChatMessageServerEvent>()) });
                _qChatWorld = w;
            }
            var arr = _qChat.ToEntityArray(Allocator.Temp);
            try
            {
                for (int i = 0; i < arr.Length && _hideLeft > 0; i++)
                {
                    var msg = em.GetComponentData<ChatMessageServerEvent>(arr[i]);
                    if (msg.MessageType != ServerChatMessageType.System) continue;
                    string s = msg.MessageText.ToString();
                    string low = s.ToLowerInvariant();
                    if (!low.Contains("corrente") && !low.Contains("classe")) continue;
                    em.DestroyEntity(arr[i]);
                    _hideLeft--;
                    Plugin.L.LogInfo($"[CorrenteRapida] Resposta do servidor (escondida do chat): {s}");
                }
            }
            finally { arr.Dispose(); }
        }
        catch (Exception e) { _hideLeft = 0; Plugin.L.LogWarning($"[CorrenteRapida] Falha ao esconder a resposta: {e.Message}"); }
    }
}
