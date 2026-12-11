using UnityEngine;

// Conecta las casillas de habilidades del HUD con las habilidades reales del héroe
// (HeroAbilityLoadout de Andrés). Solo LEE su AbilityRuntime: no cambia nada de sus scripts.
//  - Casilla 0: ATAQUE (clic / RT), como estaba.
//  - Casillas 1 y 2: las habilidades equipadas en orden (Habilidad 1, 2, 3), con su recarga,
//    su costo de energía y atenuadas cuando no alcanza la energía.
// Si no hay ninguna equipada, las casillas quedan ocultas (no se muestra algo que no existe).
// HUDJuego lo agrega solo.
public class HabilidadesHeroeHUD : MonoBehaviour
{
    // Teclas actuales de HeroControls (Andrés): Ability1 E / Y, Ability2 Q / LB, Ability3 R / B.
    static readonly string[] TECLA = { "E", "Q", "R" };
    static readonly string[] MANDO = { "Y", "LB", "B" };

    HeroAbilityLoadout loadout;
    CajaHabilidad[] cajas;
    readonly AbilityRuntime[] enCasilla = new AbilityRuntime[3];

    void Start()
    {
        loadout = FindFirstObjectByType<HeroAbilityLoadout>();
        cajas = HUDJuego.Instancia != null ? HUDJuego.Instancia.Habilidades : null;
        if (loadout == null || cajas == null) { enabled = false; return; }

        int casilla = 1;
        foreach (AbilitySlot slot in new[] { AbilitySlot.Ability1, AbilitySlot.Ability2, AbilitySlot.Ability3 })
        {
            if (casilla >= cajas.Length) break;
            AbilityRuntime a = loadout.GetAbility(slot);
            if (a == null || cajas[casilla] == null) continue;
            int i = (int)slot;
            cajas[casilla].Enlazar(Nombre(a.Data), TECLA[i], MANDO[i]);
            cajas[casilla].CambiarIcono(Icono(a.Data));
            enCasilla[casilla] = a;
            casilla++;
        }
        // Casillas sin habilidad: ocultas.
        for (int k = casilla; k < cajas.Length; k++)
            if (k > 0 && cajas[k] != null) cajas[k].gameObject.SetActive(false);
    }

    void Update()
    {
        for (int k = 1; k < enCasilla.Length && k < cajas.Length; k++)
        {
            AbilityRuntime a = enCasilla[k];
            if (a == null || cajas[k] == null) continue;
            // IsRecharging: falta al menos una carga. Con IsOnCooldown la bola de energía (3 cargas)
            // solo mostraba la recarga cuando se gastaban las tres.
            float restante = a.IsRecharging ? a.CooldownRemaining : 0f;
            string costo = a.MaxCharges > 1 ? $"x{a.CurrentCharges}" : "";
            cajas[k].MostrarEstado(restante, a.Data.Cooldown, !a.HasEnoughResource, costo);
        }
    }

    // Íconos en Resources/HEROE/Iconos (exportados de HUD.figcraft).
    static Sprite Icono(AbilityData d)
    {
        string m = (d != null ? d.actionName ?? "" : "").ToLowerInvariant();
        if (m.Contains("dagger")) return Resources.Load<Sprite>("HEROE/Iconos/hud-icono-bola-energia");
        if (m.Contains("regeneration") || m.Contains("heal")) return Resources.Load<Sprite>("HEROE/Iconos/hud-icono-curacion");
        return null;
    }

    static string Nombre(AbilityData d)
    {
        string n = d != null ? d.actionName : "";
        string m = (n ?? "").ToLowerInvariant();
        // AB_ChargedDagger lanza una bola de energía: así se llama en el juego.
        if (m.Contains("dagger")) return "BOLA DE ENERGÍA";
        if (m.Contains("regeneration")) return "REGENERACIÓN";
        if (m.Contains("heal")) return "CURACIÓN";
        return string.IsNullOrEmpty(n) ? "HABILIDAD" : n.ToUpperInvariant();
    }
}
