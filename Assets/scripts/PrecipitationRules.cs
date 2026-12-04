using System.Collections.Generic;

public static class PrecipitationRules
{
    private static readonly HashSet<(KeyIon, IonAnion)> rules = BuildRules();

    private static HashSet<(KeyIon, IonAnion)> BuildRules()
    {
        var s = new HashSet<(KeyIon, IonAnion)>();

        // Cl⁻、Br⁻、I⁻ 與 Hg₂²⁺、Cu⁺、Pb²⁺、Ag⁺、Tl⁺
        foreach (var k in new[] { KeyIon.Hg2, KeyIon.Cu1, KeyIon.Pb2, KeyIon.Ag1, KeyIon.Tl1 })
            foreach (var a in new[] { IonAnion.Cl, IonAnion.Br, IonAnion.I })
                s.Add((k, a));

        // SO₄²⁻ 與 Ca²⁺、Sr²⁺、Ba²⁺、Pb²⁺
        foreach (var k in new[] { KeyIon.Ca2, KeyIon.Sr2, KeyIon.Ba2, KeyIon.Pb2 })
            s.Add((k, IonAnion.SO4));

        // CrO₄²⁻ 與 Ba²⁺、Pb²⁺、Ag⁺
        foreach (var k in new[] { KeyIon.Ba2, KeyIon.Pb2, KeyIon.Ag1 })
            s.Add((k, IonAnion.CrO4));

        return s;
    }

    /// <summary>鑰匙（陽離子）遇到寶箱（陰離子）是否會沉澱</summary>
    public static bool Precipitates(KeyIon key, IonAnion chest)
    {
        return rules.Contains((key, chest));
    }

    /// <summary>鑰匙的化學式（支援 TMP 上下標）</summary>
    public static string KeyFormula(KeyIon k)
    {
        switch (k)
        {
            case KeyIon.Hg2: return "Hg<sub>2</sub><sup>2+</sup>";
            case KeyIon.Cu1: return "Cu<sup>+</sup>";
            case KeyIon.Pb2: return "Pb<sup>2+</sup>";
            case KeyIon.Ag1: return "Ag<sup>+</sup>";
            case KeyIon.Tl1: return "Tl<sup>+</sup>";
            case KeyIon.Ca2: return "Ca<sup>2+</sup>";
            case KeyIon.Sr2: return "Sr<sup>2+</sup>";
            case KeyIon.Ba2: return "Ba<sup>2+</sup>";
            default: return k.ToString();
        }
    }

    /// <summary>寶箱的化學式（支援 TMP 上下標）</summary>
    public static string ChestFormula(IonAnion a)
    {
        switch (a)
        {
            case IonAnion.Cl:   return "Cl<sup>-</sup>";
            case IonAnion.Br:   return "Br<sup>-</sup>";
            case IonAnion.I:    return "I<sup>-</sup>";
            case IonAnion.SO4:  return "SO<sub>4</sub><sup>2-</sup>";
            case IonAnion.CrO4: return "CrO<sub>4</sub><sup>2-</sup>";
            default: return a.ToString();
        }
    }
}