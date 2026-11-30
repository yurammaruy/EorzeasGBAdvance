#if FFEMU_EMOTE
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Client.UI;

namespace FFEmu;

// Envia um comando para o chat do jogo (usado para o emote).
internal static unsafe class ChatSender
{
    public static void Send(string text)
    {
        var ui = UIModule.Instance();
        if (ui == null) return;
        var s = Utf8String.FromString(text);
        ui->ProcessChatBoxEntry(s);
        s->Dtor(true);
    }
}
#else
namespace FFEmu;

internal static class ChatSender
{
    public static void Send(string text) { }
}
#endif
