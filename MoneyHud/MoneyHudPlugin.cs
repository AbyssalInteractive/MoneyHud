using System.Collections.Concurrent;
using Citiizen.Api;
using Citiizen.Api.Permissions;

namespace MoneyHud;

[Plugin(
    name: "MoneyHud",
    version: "1.0.0",
    author: "Abyssal Interactive",
    Description = "Affiche l'argent du joueur en haut à droite",
    Permissions = new[]
    {
        KnownPermissions.PlayersMessage,
        KnownPermissions.UiHud,
    })]
public sealed class MoneyHudPlugin : Plugin
{
    private const string HudId = "money";

    // Argent par joueur, en mémoire seulement. Pour persister, branche sur Server.Database.
    private readonly ConcurrentDictionary<int, int> _money = new();

    // Quand un joueur se connecte → on affiche le HUD avec son argent (0 par défaut).
    public override void OnPlayerJoin(IPlayer player)
    {
        _money[player.Id] = 0;
        ShowHud(player);
    }

    // Quand il part → on retire son entrée (le HUD se ferme tout seul à la déco).
    public override void OnPlayerLeave(IPlayer player)
    {
        _money.TryRemove(player.Id, out _);
    }

    [Command("setmoney", Description = "Change ton argent affiché. Usage: /setmoney <montant>")]
    private async void SetMoney(IPlayer player, string[] args)
    {
        if (args.Length < 1 || !int.TryParse(args[0], out var amount))
        {
            player.SendMessage("Usage : /setmoney <montant>");
            return;
        }
        _money[player.Id] = amount;

        // UpdateHudDataAsync pousse un nouveau {type:"update", data} dans le HUD existant,
        // sans recréer l'iframe — donc pas de flash, transition fluide.
        await Server.UI.UpdateHudDataAsync(player, HudId, new { amount });
    }

    // Helper pour la première affichage. Le HUD restera ouvert tant que le joueur est connecté.
    private async void ShowHud(IPlayer player)
    {
        await Server.UI.ShowHudAsync(
            player,
            hudId: HudId,
            hudPath: "money",                       // → charge web/money/index.html
            data: new { amount = _money[player.Id] });
    }
}