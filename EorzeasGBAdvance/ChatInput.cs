#if FFEMU_CHAT
using FFXIVClientStructs.FFXIV.Client.UI;

namespace FFEmu;

// Detecta se o jogador esta digitando em alguma caixa de texto do jogo (por exemplo, o chat).
internal static unsafe class ChatInput
{
    public static bool IsTyping()
    {
        var ui = UIModule.Instance();
        if (ui == null) return false;
        var atk = ui->GetRaptureAtkModule();
        if (atk == null) return false;
        return atk->AtkModule.IsTextInputActive();
    }
}
#else
namespace FFEmu;

internal static class ChatInput
{
    public static bool IsTyping() => false;
}
#endif
