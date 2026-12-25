namespace Markwardt.ActionSim;

/// <summary>The outfits a player can pick from. Each is a list of garments for the tailor and of what is sewn and painted onto them, so a new one needs no new shapes.</summary>
internal sealed class OutfitBook
{
    /// <summary>Lays out every outfit.</summary>
    public OutfitBook()
        => All =
        [
            new("Wayfarer", [new("Jacket", Dye.Azure), new("Shirt", Dye.Cream), new("Trousers", Dye.Navy), new("Trim", Dye.Gold), new("Boots", Dye.Brown)], 3, Wayfarer),
            new("Vanguard", [new("Plate", Dye.Silver), new("Tabard", Dye.Crimson), new("Mail", Dye.Slate), new("Trim", Dye.Gold), new("Greaves", Dye.Charcoal)], 3, Vanguard),
            new("Arcanist", [new("Robe", Dye.Violet), new("Lining", Dye.Cream), new("Sash", Dye.Gold), new("Trim", Dye.Cyan), new("Shoes", Dye.Plum)], 3, Arcanist),
            new("Brawler", [new("Vest", Dye.Scarlet), new("Shirt", Dye.Charcoal), new("Trousers", Dye.Cream), new("Sash", Dye.Gold), new("Wraps", Dye.White)], 3, Brawler),
            new("Cadet", [new("Coat", Dye.Navy), new("Trousers", Dye.White), new("Trim", Dye.Gold), new("Gloves", Dye.White), new("Boots", Dye.Black)], 2, Cadet),
            new("Dancer", [new("Top", Dye.Rose), new("Skirt", Dye.White), new("Stockings", Dye.Plum), new("Ribbon", Dye.Gold), new("Shoes", Dye.Crimson)], 3, Dancer),
            new("Ranger", [new("Tunic", Dye.Tan), new("Cloak", Dye.Forest), new("Leggings", Dye.Charcoal), new("Trim", Dye.Orange), new("Boots", Dye.Brown)], 3, Ranger),
            new("Drifter", [new("Coat", Dye.Crimson), new("Shirt", Dye.White), new("Trousers", Dye.Charcoal), new("Trim", Dye.Gold), new("Shoes", Dye.Slate)], 3, Drifter)
        ];

    private readonly int[] sides = [1, -1];

    /// <summary>Every outfit.</summary>
    public IReadOnlyList<OutfitStyle> All { get; }

    // A short jacket that stands open over a longer shirt, wide trousers that pool on heavy boots, and two straps that swing from the belt.
    private void Wayfarer(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint jacket = fit.Part(0);
        Paint shirt = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint boots = fit.Part(4) with { Gloss = 0.1f };
        Paint lining = trim.Lit(-0.3f);

        Sheet inner = tailor.Top(shirt, body.Belt - 0.085f, 0.008f, 0.036f, 0.006f);
        inner.Trim(shirt.Lit(-0.3f), 0.013f, Edges.Start).Seam(0, [new(0, body.Bust + 0.05f), new(0, body.Belt - 0.075f)], false, 0.4f);
        tailor.Neckline(inner, 0.075f, 0.066f, 1.25f, shirt.Lit(-0.35f), 0.01f);
        inner.Line(fit.Leather, 0, 0.0045f, [new(-0.058f, body.Collar), new(-0.03f, body.Bust + 0.07f), new(0, body.Bust + 0.028f), new(0.03f, body.Bust + 0.07f), new(0.058f, body.Collar)]);
        tailor.Gem(trim, fit.Brass, body.Bust + 0.014f, 0.032f);

        Sheet coat = tailor.Jacket(jacket, lining, body.Belt + 0.028f, 0.15f, 0.15f, 0.018f, 0.05f);
        coat.Ring(body.Bust + 0.066f).Ring(body.Belt + 0.076f, 0.5f);
        coat.Seam(0.5f, [new(-0.013f, body.Bust + 0.066f), new(-0.013f, body.Belt + 0.07f)], false, 0.5f).Seam(0.5f, [new(0.013f, body.Bust + 0.066f), new(0.013f, body.Belt + 0.07f)], false, 0.5f);
        coat.Chevrons(trim, 0.5f, new Vector2(0, body.Bust - 0.02f), 0.085f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            coat.Pocket(anchor, new Vector2(side * 0.13f, body.Bust - 0.005f), new Vector2(0.064f, -0.078f), jacket.Lit(0.14f)).Stud(fit.Steel, anchor, new Vector2(side * 0.13f, body.Bust + 0.013f), 0.0058f);
            coat.Seam(anchor, [new(side * 0.21f, body.Bust + 0.03f), new(side * 0.2f, body.Belt + 0.07f)], true, 0.5f);
            coat.Line(trim, anchor, 0.013f, [new(side * 0.1f, body.Belt + 0.078f), new(side * 0.16f, body.Belt + 0.12f), new(side * 0.24f, body.Belt + 0.13f)]);
        }

        coat.Trim(trim, 0.026f, Edges.Start).Teeth(fit.Steel, jacket.Lit(-0.65f), 0.015f);
        Sheet sleeve = tailor.Sleeves(jacket, 0.4f, 0.014f, 0.024f, lining);
        sleeve.Trim(trim, 0.02f, Edges.End).Ring(0.05f).Ring(0.33f, 0.4f);
        tailor.Collar(jacket, trim, 0.056f, 0.03f, 0.14f, 0.014f).Trim(jacket.Lit(-0.5f), 0.007f, Edges.End);

        tailor.Belt(fit.Hide, fit.Steel, body.Belt - 0.026f, 0.036f, 0.009f, 0.024f, 0.05f);
        Pouch(tailor, fit.Hide, -0.2f, body.Belt - 0.045f, new Vector2(0.075f, 0.085f));
        float behind = body.TrunkBack[body.Belt - 0.03f] - 0.034f;
        tailor.Ribbon(trim, BodyBone.Hips, new Vector3(0.085f, body.Belt - 0.03f, behind), new Vector3(0.11f, body.Belt - 0.36f, behind - 0.05f), 0.036f, null, -0.02f).Trim(trim.Lit(-0.4f), 0.006f, Edges.Sides | Edges.End);
        tailor.Ribbon(trim, BodyBone.Hips, new Vector3(0.05f, body.Belt - 0.03f, behind - 0.006f), new Vector3(0.055f, body.Belt - 0.25f, behind - 0.05f), 0.036f, null, -0.02f).Trim(trim.Lit(-0.4f), 0.006f, Edges.Sides | Edges.End);

        Sheet legs = tailor.Trousers(cloth, 1.07f, new Profile((-0.1f, 0.006f), (0.05f, 0.016f), (0.2f, 0.032f), (0.45f, 0.052f), (0.7f, 0.06f), (0.88f, 0.07f), (0.98f, 0.069f), (1.07f, 0.06f)));
        Cargo(fit, legs, cloth);
        legs.Line(trim, 0.25f, 0.008f, [new(-0.012f, -0.05f), new(-0.012f, 0.14f)], false).Line(trim, 0.25f, 0.008f, [new(0.012f, -0.05f), new(0.012f, 0.14f)], false);
        legs.Trim(cloth.Lit(-0.3f), 0.018f, Edges.End);

        Sheet back = tailor.Gloves(fit.Leather, 0.86f, fit.Leather, null, 0.006f, 0.006f, hand => hand.Band(trim, 0.34f, 0.46f).Ring(0.3f, 0.4f));
        back.Band(trim, 0.9f, 0.925f).Buckle(fit.Steel, 0, new Vector2(0, 0.955f), new Vector2(0.024f, 0.018f));
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber, 0.165f, 1.14f, 0.046f);
        Toe(upper, boots.Lit(-0.35f), 0.15f);
        upper.Band(fit.Leather, 0.52f, 0.62f).Band(fit.Leather, 0.74f, 0.84f).Buckle(fit.Steel, 0.12f, new Vector2(0, 0.57f), new Vector2(0.026f, 0.022f)).Buckle(fit.Steel, 0.12f, new Vector2(0, 0.79f), new Vector2(0.026f, 0.022f));
        Tread(sole);
    }

    // Plate over quilted mail, with a tabard in front and behind.
    private void Vanguard(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint plate = fit.Part(0) with { Gloss = 0.3f };
        Paint tabard = fit.Part(1);
        Paint mail = fit.Part(2);
        Paint trim = fit.Part(3) with { Gloss = 0.25f };
        Paint greaves = fit.Part(4) with { Gloss = 0.25f };
        Paint inside = tabard.Lit(-0.55f);

        tailor.Top(mail, body.Belt - 0.02f, 0.002f).Quilt();
        tailor.Trousers(mail, 0.62f, new Profile((-0.1f, 0.006f), (0.2f, 0.012f), (0.62f, 0.012f))).Quilt(0.034f);
        tailor.Sleeves(mail, 0.95f, 0.006f).Quilt();
        tailor.Collar(mail, mail.Lit(-0.4f), 0.05f, 0.006f, 0.008f).Ring(0.55f).Trim(trim, 0.008f, Edges.End);

        float low = body.Belt + 0.03f;
        Sheet chest = tailor.Top(plate, low, 0.019f, 0.012f, 0.011f, body.Collar - 0.014f);
        chest.Seam(0, [new(0, body.Collar), new(0, low)], false, 0.7f).Seam(0.5f, [new(0, body.Collar), new(0, low)], false, 0.7f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            chest.Seam(anchor, [new(0, body.Bust - 0.06f), new(side * 0.075f, body.Bust - 0.078f), new(side * 0.15f, body.Bust - 0.03f), new(side * 0.18f, body.Bust + 0.05f)], true, 0.95f);
            chest.Seam(anchor, [new(side * 0.01f, body.Bust - 0.13f), new(side * 0.09f, body.Bust - 0.118f), new(side * 0.2f, body.Bust - 0.14f)], true, 0.7f);
            chest.Dab(0.22f, anchor, new Vector2(side * 0.07f, body.Bust + 0.03f), new Vector2(0.05f, 0.06f));
            chest.Stud(trim, anchor, new Vector2(side * 0.155f, body.Bust + 0.075f), 0.0075f).Stud(trim, anchor, new Vector2(side * 0.21f, body.Bust - 0.075f), 0.006f).Stud(trim, anchor, new Vector2(side * 0.21f, body.Bust - 0.16f), 0.006f);
            chest.Seam(0.5f, [new(side * 0.02f, body.Bust - 0.05f), new(side * 0.09f, body.Bust - 0.02f), new(side * 0.15f, body.Bust + 0.07f)], true, 0.8f);
        }

        chest.Trim(trim, 0.014f, Edges.Start | Edges.End);
        tailor.Gem(tabard with { Gloss = 0.4f }, trim, body.Bust + 0.036f, 0.052f);

        Sheet front = tailor.Panel(tabard, inside, body.Belt + 0.024f, 0.52f, 0, new Vector2(0.13f, 0.17f), 0.022f, 0.022f, 0.05f);
        front.Trim(trim, 0.013f, Edges.Sides | Edges.End).Chevrons(trim, 0, new Vector2(0, 0.6f), 0.085f, true);
        tailor.Panel(tabard, inside, body.Belt + 0.024f, 0.48f, 0.5f, new Vector2(0.16f, 0.21f), 0.022f, 0.026f, 0.05f).Trim(trim, 0.013f, Edges.Sides | Edges.End);
        Sheet faulds = tailor.Skirt(plate, plate.Lit(-0.6f), body.Belt + 0.026f, body.Belt - 0.095f, 0.032f, (0.07f, 0.08f), 0, 0.026f);
        faulds.Ring(0.36f, 0.9f).Ring(0.68f, 0.9f).Trim(trim, 0.01f, Edges.End | Edges.Sides);
        tailor.Belt(fit.Hide, trim, body.Belt + 0.034f, 0.038f);

        foreach ((float from, float to, float ease, float reach) in new[] { (0.12f, 0.34f, 0.018f, 0.27f), (-0.16f, 0.2f, 0.03f, 0.31f) })
        {
            tailor.Pauldrons(plate, from, to, ease, reach).Trim(trim, 0.011f, Edges.End | Edges.Sides).Seam(0, [new(0, from), new(0, to)], false, 0.6f);
        }

        Sheet guards = tailor.Gloves(plate, 0.58f, fit.Leather, fit.Leather, 0.007f, 0.02f, hand => hand.Band(plate, 0.12f, 0.8f).Ring(0.35f, 0.8f).Ring(0.6f, 0.8f));
        guards.Trim(trim, 0.012f, Edges.Start).Ring(0.72f, 0.8f).Ring(0.88f, 0.8f).Seam(0, [new(0, 0.6f), new(0, 0.95f)], false, 0.6f);

        Sheet shins = tailor.Hose(greaves, 0.53f, 1, 0.012f, 0.012f);
        shins.Seam(0, [new(0, 0.54f), new(0, 1)], false, 0.9f).Trim(trim, 0.012f, Edges.Start).Ring(0.86f, 0.8f).Band(fit.Hide, 0.68f, 0.71f).Band(fit.Hide, 0.78f, 0.81f);
        Sheet? knees = null;

        foreach (int side in sides)
        {
            knees = tailor.Patch(fit.Body.Leg(side), plate, (0.41f, 0.55f), 0, 0.17f, 0.03f, 0.012f, 0.25f, knees);
        }

        knees!.Trim(trim, 0.009f, Edges.Start | Edges.End | Edges.Sides).Seam(0, [new(0, 0.4f), new(0, 0.56f)], false, 0.7f);
        (Sheet upper, Sheet sole) = tailor.Shoes(greaves, fit.Rubber.Lit(-0.4f), 0.15f, 1.1f, 0.04f);

        foreach (float along in new[] { 0.34f, 0.5f, 0.66f })
        {
            upper.Seam(0, [new(-0.06f, along + 0.1f), new(0, along - 0.04f), new(0.06f, along + 0.1f)], true, 0.95f);
        }

        upper.Trim(trim, 0.008f, Edges.Start);
        Tread(sole);
    }

    // A long robe that opens from the waist down, a sash wound around it and sleeves like bells.
    private void Arcanist(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint robe = fit.Part(0);
        Paint lining = fit.Part(1);
        Paint sash = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint shoes = fit.Part(4);

        Sheet inner = tailor.Top(lining, body.Belt - 0.02f, 0.003f);
        inner.Seam(0, [new(0, body.Bust + 0.06f), new(0, body.Belt)], false, 0.5f);
        tailor.Neckline(inner, 0.06f, 0.056f, 1.2f, trim, 0.009f);
        Sheet legs = tailor.Trousers(lining.Lit(-0.12f), 1.02f, new Profile((-0.1f, 0.006f), (0.15f, 0.014f), (0.5f, 0.03f), (0.8f, 0.044f), (1.02f, 0.05f)));
        legs.Trim(trim, 0.012f, Edges.End);

        Sheet coat = tailor.Jacket(robe, lining, body.Belt + 0.006f, 0.05f, 0.17f, 0.016f, 0.004f);
        coat.Ring(body.Bust + 0.07f, 0.5f).Seam(0.5f, [new(0, body.Collar), new(0, body.Belt)], false, 0.6f);
        coat.Trim(robe.Lit(-0.45f), 0.03f, Edges.Sides).Trim(trim, 0.017f, Edges.Sides);

        Sheet skirt = tailor.Skirt(robe, lining, body.Belt + 0.012f, 0.2f, 0.12f, (0.035f, 0.115f), 0, 0.012f);
        skirt.Ring(0.86f, 0.5f).Trim(robe.Lit(-0.45f), 0.042f, Edges.Sides | Edges.End).Trim(trim, 0.024f, Edges.Sides | Edges.End);

        foreach (float turn in new[] { 0.25f, 0.5f, 0.75f })
        {
            skirt.Chevrons(trim, turn, new Vector2(0, 0.76f), 0.1f, true);
        }

        Sheet band = tailor.Band(sash, body.Belt + 0.04f, 0.11f, 0.01f);

        foreach ((float turn, float strength) in new[] { (0.1f, 0.5f), (0.3f, -0.45f), (0.5f, 0.5f), (0.7f, -0.45f), (0.9f, 0.5f) })
        {
            band.Crease(turn, new Vector2(-0.11f, 0.24f), new Vector2(0.11f, 0.42f), 0.01f, strength).Crease(turn, new Vector2(-0.12f, 0.72f), new Vector2(0.1f, 0.62f), 0.009f, strength);
        }

        band.Trim(trim, 0.007f, Edges.Start | Edges.End);
        float ahead = tailor.Trunk.At(body.Belt + 0.02f, 0, tailor.Worn(body.Belt + 0.02f) + 0.014f).Z;
        tailor.Ribbon(sash, BodyBone.Hips, new Vector3(0.05f, body.Belt + 0.02f, ahead), new Vector3(0.075f, body.Belt - 0.4f, ahead + 0.075f), 0.075f, Vector3.Back).Trim(trim, 0.009f, Edges.End);
        tailor.Ribbon(sash, BodyBone.Hips, new Vector3(0.035f, body.Belt + 0.02f, ahead + 0.004f), new Vector3(0.0f, body.Belt - 0.27f, ahead + 0.07f), 0.07f, Vector3.Back).Trim(trim, 0.009f, Edges.End);
        tailor.Plate(sash.Lit(-0.12f), body.Belt + 0.035f, new Vector2(0.056f, 0.066f), 0.024f, 0.07f).Crease(0.07f, new Vector2(-0.008f, 0), new Vector2(-0.004f, 1), 0.008f, 0.6f);
        tailor.Gem(trim with { Glow = 0.25f }, sash, body.Bust + 0.032f, 0.044f);

        tailor.Sleeves(robe, 0.94f, 0.012f, 0.085f, lining).Trim(robe.Lit(-0.45f), 0.036f, Edges.End).Trim(trim, 0.02f, Edges.End).Ring(0.05f);
        tailor.Pauldrons(robe, -0.13f, 0.24f, 0.03f, 0.36f).Trim(trim, 0.014f, Edges.End | Edges.Sides).Chevrons(trim, 0, new Vector2(0, 0.1f), 0.05f, true);
        tailor.Collar(robe, lining, 0.095f, 0.042f, 0.13f, 0.03f).Trim(trim, 0.011f, Edges.End | Edges.Sides);

        (Sheet upper, Sheet sole) = tailor.Shoes(shoes, fit.Rubber.Lit(-0.5f), 0.14f, 1, 0.034f);
        Toe(upper, trim, 0.1f);
        upper.Trim(trim, 0.009f, Edges.End);
        Tread(sole);
    }

    // An open vest over a loose top, a knotted sash, trousers like balloons and wraps on arms and shins.
    private void Brawler(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint vest = fit.Part(0);
        Paint shirt = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint sash = fit.Part(3);
        Paint wraps = fit.Part(4);

        Sheet inner = tailor.Top(shirt, body.Belt - 0.02f, 0.007f);
        tailor.Neckline(inner, 0.055f, 0.074f, 2, shirt.Lit(0.35f), 0.008f);

        foreach (float place in new[] { -0.036f, 0, 0.036f })
        {
            inner.Line(sash, 0, 0.017f, [new(place + 0.05f, body.Bust + 0.03f), new(place + 0.012f, body.Bust - 0.06f), new(place - 0.045f, body.Bust - 0.16f)], true, 0.95f);
        }

        Sheet coat = tailor.Jacket(vest, sash.Lit(-0.35f), body.Belt + 0.066f, 0.19f, 0.17f, 0.017f, 0.04f);
        coat.Ring(body.Bust + 0.07f).Seam(0.5f, [new(0, body.Bust + 0.07f), new(0, body.Belt + 0.1f)], false, 0.5f);
        coat.Area(wraps, 0.5f, [new(-0.075f, body.Bust + 0.045f), new(0.075f, body.Bust + 0.045f), new(0, body.Bust - 0.075f)]).Area(vest, 0.5f, [new(-0.045f, body.Bust + 0.03f), new(0.045f, body.Bust + 0.03f), new(0, body.Bust - 0.045f)]);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            coat.Pocket(anchor, new Vector2(side * 0.145f, body.Bust - 0.055f), new Vector2(0.06f, -0.07f), vest.Lit(0.14f));
            coat.Line(wraps, anchor, 0.012f, [new(side * 0.115f, body.Bust + 0.09f), new(side * 0.125f, body.Bust + 0.01f)], false).Line(wraps, anchor, 0.006f, [new(side * 0.135f, body.Bust + 0.09f), new(side * 0.145f, body.Bust + 0.01f)], false);
        }

        coat.Band(vest.Lit(-0.4f), body.Belt + 0.06f, body.Belt + 0.1f).Ribs(body.Belt + 0.066f, body.Belt + 0.1f).Teeth(fit.Steel, vest.Lit(-0.65f), 0.014f);
        tailor.Sleeves(vest, 0.09f, 0.013f, 0.012f, sash.Lit(-0.35f)).Trim(wraps, 0.009f, Edges.End);
        tailor.Collar(vest, sash, 0.052f, 0.042f, 0.17f, 0.018f).Trim(wraps, 0.007f, Edges.End);

        Sheet legs = tailor.Trousers(cloth, 0.82f, new Profile((-0.1f, 0.008f), (0.05f, 0.02f), (0.25f, 0.044f), (0.5f, 0.066f), (0.68f, 0.072f), (0.76f, 0.05f), (0.8f, 0.018f), (0.82f, 0.012f)));
        legs.Line(sash, 0.25f, 0.026f, [new(0, -0.08f), new(0, 0.76f)], false).Line(cloth, 0.25f, 0.007f, [new(0, -0.08f), new(0, 0.76f)], false);
        legs.Gathers(0.79f, 0.56f, 0.04f, 0.42f);
        legs.Band(cloth.Lit(-0.35f), 0.785f, 0.83f).Ribs(0.785f, 0.82f);
        legs.Pocket(0.1f, new Vector2(0, 0.09f), new Vector2(0.08f, 0.1f));

        Sheet band = tailor.Band(sash, body.Belt - 0.006f, 0.064f, 0.013f, 0.014f);

        foreach (float turn in new[] { 0.08f, 0.28f, 0.48f, 0.68f, 0.88f })
        {
            band.Crease(turn, new Vector2(-0.1f, 0.35f), new Vector2(0.1f, 0.6f), 0.01f, 0.55f);
        }

        float height = body.Belt - 0.018f;
        Vector3 knot = tailor.Trunk.At(height, 0.12f, tailor.Worn(height) + 0.022f);
        fit.Bow(sash, Bind.To(BodyBone.Hips), knot, 0.1f, new Vector3(0.7f, 0, 1));
        tailor.Ribbon(sash, BodyBone.Hips, knot, knot + new Vector3(0.06f, -0.36f, 0.05f), 0.07f, new Vector3(0.7f, 0, 1), -0.05f).Trim(sash.Lit(-0.4f), 0.008f, Edges.End);
        tailor.Ribbon(sash, BodyBone.Hips, knot, knot + new Vector3(0.02f, -0.25f, 0.075f), 0.065f, new Vector3(0.7f, 0, 1), -0.05f).Trim(sash.Lit(-0.4f), 0.008f, Edges.End);

        tailor.Gloves(wraps, 0.58f, wraps, null, 0.005f, 0.002f, hand => hand.Wound(0.022f, 0.5f)).Wound(0.026f).Band(vest, 0.6f, 0.63f);
        tailor.Hose(wraps, 0.78f, 1, 0.005f).Wound(0.028f);
        (Sheet upper, Sheet sole) = tailor.Shoes(vest, fit.Rubber, 0.17f, 1.14f, 0.046f);
        Toe(upper, wraps, 0.16f);
        upper.Laces(wraps, fit.Steel, 0, new Vector2(0.024f, 0.5f), new Vector2(0.026f, 0.94f), 4, 0.007f).Area(sash, 0.26f, [new(-0.03f, 0.3f), new(0.05f, 0.3f), new(0.02f, 0.66f), new(-0.01f, 0.66f)]);
        Tread(sole);
    }

    // A buttoned coat with epaulettes and half a cape, tall boots and white gloves.
    private void Cadet(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint coat = fit.Part(0);
        Paint cloth = fit.Part(1);
        Paint trim = fit.Part(2);
        Paint gloves = fit.Part(3);
        Paint boots = fit.Part(4) with { Gloss = 0.25f };

        Sheet sheet = tailor.Top(coat, body.Belt - 0.15f, 0.013f, 0.05f, 0.008f);
        sheet.Area(coat.Lit(0.12f), 0, [new(-0.075f, body.Collar), new(0.075f, body.Collar), new(0.062f, body.Belt), new(0.04f, body.Belt - 0.16f), new(-0.04f, body.Belt - 0.16f), new(-0.062f, body.Belt)]);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Line(trim, anchor, 0.007f, [new(side * 0.075f, body.Collar), new(side * 0.062f, body.Belt), new(side * 0.04f, body.Belt - 0.16f)], false);
            sheet.Seam(anchor, [new(side * 0.2f, body.Bust + 0.03f), new(side * 0.17f, body.Waist), new(side * 0.19f, body.Belt - 0.15f)], true, 0.5f).Seam(0.5f, [new(side * 0.06f, body.Collar - 0.02f), new(side * 0.05f, body.Waist), new(side * 0.06f, body.Belt - 0.15f)], true, 0.5f);
            sheet.Pocket(anchor, new Vector2(side * 0.13f, body.Belt - 0.07f), new Vector2(0.075f, -0.05f), coat.Lit(0.12f));

            for (int row = 0; row < 4; row++)
            {
                sheet.Stud(trim, anchor, new Vector2(side * (0.05f - (row * 0.004f)), body.Bust + 0.06f - (row * 0.068f)), 0.0085f);
            }
        }

        sheet.Line(coat.Lit(-0.75f), 0, 0.012f, [new(0, body.Belt - 0.03f), new(0, body.Belt - 0.16f)], false).Trim(trim, 0.015f, Edges.Start);
        tailor.Collar(coat, trim, 0.06f, 0.01f, 0.016f, 0, 0.008f).Trim(trim, 0.009f, Edges.End);
        tailor.Belt(fit.Leather, trim, body.Belt + 0.002f, 0.044f);
        tailor.Strap(fit.Leather, -1, body.Belt + 0.01f, 0.026f);

        Sheet sleeve = tailor.Sleeves(coat, 0.95f, 0.009f, 0.008f, trim.Lit(-0.4f));
        sleeve.Band(coat.Lit(-0.5f), 0.74f, 0.96f).Trim(trim, 0.013f, Edges.End).Ring(0.05f).Band(trim, 0.735f, 0.755f).Stud(trim, 0.4f, new Vector2(0, 0.82f), 0.006f).Stud(trim, 0.4f, new Vector2(0, 0.88f), 0.006f);
        tailor.Pauldrons(coat, -0.2f, 0.1f, 0.014f, 0.17f).Trim(trim, 0.012f, Edges.End | Edges.Sides).Stud(trim, 0, new Vector2(0, -0.08f), 0.007f);
        tailor.Cape(coat, trim.Lit(-0.12f), 0.52f, 0.25f, 0.13f, 0.07f).Trim(trim, 0.014f, Edges.End | Edges.Sides).Chevrons(trim, 0.5f, new Vector2(0, 0.6f), 0.11f, true);

        Sheet legs = tailor.Trousers(cloth, 0.62f, new Profile((-0.1f, 0.006f), (0.15f, 0.012f), (0.4f, 0.011f), (0.62f, 0.004f)));
        legs.Line(trim, 0.25f, 0.018f, [new(0, -0.08f), new(0, 0.6f)], false).Seam(0, [new(0, 0.12f), new(0, 0.6f)], true, 0.35f);
        tailor.Hose(boots, 0.5f, 1, 0.012f, 0.012f).Trim(boots.Lit(-0.5f), 0.02f, Edges.Start).Band(trim, 0.528f, 0.538f).Rumple(0, new Vector2(0, 0.92f), new Vector2(0.05f, 0.05f), 4, 0.09f, 0.1f, 0.5f).Seam(0.25f, [new(0, 0.52f), new(0, 1)], false, 0.5f);
        tailor.Gloves(gloves, 0.9f, gloves, gloves, 0.006f, 0.012f, hand =>
        {
            foreach (float across in new[] { -0.014f, 0, 0.014f })
            {
                hand.Seam(0, [new(across, 0.3f), new(across, 0.75f)], false, 0.55f);
            }
        }).Trim(gloves.Lit(-0.3f), 0.007f, Edges.Start);
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber.Lit(-0.6f), 0.15f, 1.02f, 0.04f);
        Toe(upper, boots.Lit(0.12f), 0.12f);
        upper.Band(fit.Leather, 0.62f, 0.76f).Buckle(trim, 0.2f, new Vector2(0, 0.69f), new Vector2(0.026f, 0.024f));
        Tread(sole);
    }

    // A zipped top with puffed sleeves, a skirt in pleats and layers, long stockings and laced boots.
    private void Dancer(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint top = fit.Part(0);
        Paint skirt = fit.Part(1);
        Paint hose = fit.Part(2);
        Paint ribbon = fit.Part(3);
        Paint shoes = fit.Part(4);

        tailor.Top(skirt, body.Belt - 0.02f, 0.003f);
        Sheet sheet = tailor.Top(top, body.Belt + 0.042f, 0.009f, 0.02f, 0.006f);
        tailor.Neckline(sheet, 0.045f, 0.062f, 3.5f, skirt, 0.011f);
        sheet.Ring(body.Bust - 0.062f, 0.6f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Seam(anchor, [new(side * 0.09f, body.Collar - 0.02f), new(side * 0.075f, body.Bust - 0.05f), new(side * 0.06f, body.Belt + 0.05f)], true, 0.55f);
            sheet.Area(skirt, anchor, [new(side * 0.1f, body.Belt + 0.045f), new(side * 0.16f, body.Belt + 0.115f), new(side * 0.26f, body.Belt + 0.115f), new(side * 0.26f, body.Belt + 0.03f)]).Line(ribbon, anchor, 0.006f, [new(side * 0.1f, body.Belt + 0.045f), new(side * 0.16f, body.Belt + 0.115f), new(side * 0.27f, body.Belt + 0.118f)], false);
        }

        sheet.Zip(fit.Steel, top.Lit(-0.55f), 0, [new(0, body.Collar - 0.045f), new(0, body.Belt + 0.03f)], 0.022f).Trim(ribbon, 0.011f, Edges.Start);
        tailor.Sleeves(top, 0.2f, 0.008f, 0, top.Lit(-0.5f), 0.022f).Trim(ribbon, 0.012f, Edges.End).Gathers(0.19f, 0.02f, 0.026f, 0.4f);

        tailor.Trousers(hose.Lit(-0.35f), 0.17f, new Profile((-0.1f, 0.006f), (0.17f, 0.007f)));
        tailor.Skirt(top, top.Lit(-0.5f), body.Belt - 0.03f, body.Crotch - 0.085f, 0.055f, null, 16, 0.008f).Trim(ribbon, 0.008f, Edges.End);
        tailor.Skirt(skirt, skirt.Lit(-0.5f), body.Belt + 0.014f, body.Crotch - 0.03f, 0.075f, null, 14, 0.012f).Band(ribbon, 0.8f, 0.86f).Trim(skirt.Lit(-0.25f), 0.006f, Edges.End);
        tailor.Band(ribbon, body.Belt + 0.022f, 0.052f, 0.01f).Crease(0, new Vector2(-0.12f, 0.4f), new Vector2(0.12f, 0.55f), 0.009f, 0.45f).Crease(0.25f, new Vector2(-0.1f, 0.6f), new Vector2(0.1f, 0.4f), 0.009f, 0.45f).Crease(0.75f, new Vector2(-0.1f, 0.4f), new Vector2(0.1f, 0.6f), 0.009f, 0.45f);
        Vector3 knot = tailor.Trunk.At(body.Belt + 0.03f, 0.5f, tailor.Worn(body.Belt + 0.03f) + 0.03f);
        fit.Bow(ribbon, Bind.To(BodyBone.Hips), knot, 0.27f, Vector3.Forward);
        tailor.Ribbon(ribbon, BodyBone.Hips, knot, new Vector3(0.09f, body.Belt - 0.42f, knot.Z - 0.12f), 0.07f).Trim(ribbon.Lit(-0.35f), 0.008f, Edges.End);
        tailor.Ribbon(ribbon, BodyBone.Hips, knot, new Vector3(-0.08f, body.Belt - 0.34f, knot.Z - 0.12f), 0.07f).Trim(ribbon.Lit(-0.35f), 0.008f, Edges.End);

        tailor.Gloves(hose, 0.56f, null, null, 0.005f, 0.012f).Trim(ribbon, 0.012f, Edges.Start).Rumple(0, new Vector2(0, 0.8f), new Vector2(0.04f, 0.1f), 5, 0.06f, 0.1f, 0.4f, 0.01f).Rumple(0.5f, new Vector2(0, 0.8f), new Vector2(0.04f, 0.1f), 4, 0.06f, 0.1f, 0.4f, 0.01f).Trim(hose.Lit(0.3f), 0.007f, Edges.End);
        Sheet stockings = tailor.Hose(hose, 0.27f, 1, 0.004f, 0.003f);
        stockings.Trim(ribbon, 0.014f, Edges.Start).Band(hose.Lit(-0.4f), 0.287f, 0.32f).Seam(0.5f, [new(0, 0.3f), new(0, 1)], false, 0.4f);
        (Sheet upper, Sheet sole) = tailor.Shoes(shoes, fit.Rubber.Lit(-0.45f), 0.215f, 1.1f, 0.058f, 0.012f);
        Toe(upper, skirt, 0.13f);
        upper.Laces(skirt, fit.Steel, 0, new Vector2(0.018f, 0.42f), new Vector2(0.022f, 0.94f), 5, 0.006f).Trim(ribbon, 0.011f, Edges.End).Seam(0.5f, [new(0, 0.1f), new(0, 0.95f)], false, 0.6f);
        Tread(sole);
    }

    // A belted tunic, a hood that lies on the shoulders with a short cloak, bracers and boots with a fold.
    private void Ranger(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint tunic = fit.Part(0);
        Paint cloak = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint boots = fit.Part(4) with { Gloss = 0.08f };

        Sheet sheet = tailor.Top(tunic, body.Crotch - 0.02f, 0.009f, 0.05f, 0.008f);
        tailor.Neckline(sheet, 0.11f, 0.05f, 1, trim, 0.011f);
        sheet.Laces(fit.Hide, fit.Brass, 0, new Vector2(0.02f, body.Bust + 0.045f), new Vector2(0.03f, body.Bust + 0.1f), 2, 0.005f);
        sheet.Ring(body.Crotch + 0.045f, 0.4f).Trim(trim, 0.016f, Edges.Start);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Seam(anchor, [new(side * 0.1f, body.Collar - 0.015f), new(side * 0.12f, body.Bust), new(side * 0.09f, body.Belt), new(side * 0.11f, body.Crotch - 0.02f)], true, 0.55f);
            sheet.Area(tunic.Lit(-0.35f), anchor, [new(side * 0.21f, body.Crotch - 0.03f), new(side * 0.245f, body.Belt - 0.06f), new(side * 0.28f, body.Crotch - 0.03f)]).Line(trim, anchor, 0.007f, [new(side * 0.205f, body.Crotch - 0.03f), new(side * 0.245f, body.Belt - 0.06f), new(side * 0.285f, body.Crotch - 0.03f)], false);
        }

        tailor.Belt(fit.Hide, fit.Brass, body.Belt + 0.004f, 0.044f);
        tailor.Belt(fit.Leather, fit.Steel, body.Belt - 0.05f, 0.028f, 0.011f, 0.03f, -0.09f);
        Pouch(tailor, fit.Hide, 0.2f, body.Belt - 0.062f, new Vector2(0.078f, 0.09f));
        Pouch(tailor, fit.Hide.Lit(-0.15f), -0.29f, body.Belt - 0.03f, new Vector2(0.066f, 0.074f));
        tailor.Strap(fit.Hide, -1, body.Belt + 0.02f, 0.032f).Buckle(fit.Brass, 0.02f, new Vector2(0, 0.5f), new Vector2(0.04f, 0.036f));

        tailor.Sleeves(cloth.Lit(0.12f), 0.93f, 0.006f);
        tailor.Sleeves(tunic, 0.46f, 0.016f, 0.018f, trim.Lit(-0.4f)).Trim(trim, 0.013f, Edges.End).Ring(0.05f);
        Sheet guards = tailor.Gloves(fit.Hide, 0.6f, fit.Leather, null, 0.012f, 0.008f, hand => hand.Band(fit.Hide, 0.3f, 0.45f));
        guards.Trim(fit.Hide.Lit(-0.45f), 0.009f, Edges.Start).Band(fit.Leather, 0.68f, 0.72f).Band(fit.Leather, 0.82f, 0.86f).Buckle(fit.Brass, 0.12f, new Vector2(0, 0.7f), new Vector2(0.022f, 0.022f)).Buckle(fit.Brass, 0.12f, new Vector2(0, 0.84f), new Vector2(0.022f, 0.022f)).Chevrons(trim, 0, new Vector2(0, 0.77f), 0.03f, true);
        tailor.Cape(cloak, trim.Lit(-0.45f), 0.54f, 0.3f, 0.2f).Trim(cloak.Lit(-0.4f), 0.024f, Edges.End | Edges.Sides).Trim(trim, 0.009f, Edges.End);
        tailor.Hood(cloak, trim.Lit(-0.45f), 1.05f, 0.075f).Trim(trim, 0.009f, Edges.End);
        tailor.Gem(trim, fit.Brass, body.Collar - 0.05f, 0.036f);

        Sheet legs = tailor.Trousers(cloth, 0.7f, new Profile((-0.1f, 0.006f), (0.15f, 0.013f), (0.45f, 0.014f), (0.7f, 0.006f)));
        legs.Area(cloth.Lit(-0.35f), 0, [new(-0.05f, 0.39f), new(0.05f, 0.39f), new(0.045f, 0.56f), new(-0.045f, 0.56f)], true).Stitches(cloth.Lit(0.4f), 0, 0, [new(-0.043f, 0.4f), new(0.043f, 0.4f)], false).Seam(0.25f, [new(0, -0.05f), new(0, 0.7f)], false, 0.5f);
        tailor.Hose(boots, 0.6f, 1, 0.014f).Band(fit.Hide, 0.76f, 0.795f).Band(fit.Hide, 0.88f, 0.915f).Buckle(fit.Brass, 0.12f, new Vector2(0, 0.778f), new Vector2(0.026f, 0.026f)).Buckle(fit.Brass, 0.12f, new Vector2(0, 0.898f), new Vector2(0.026f, 0.026f));
        tailor.Hose(boots.Lit(0.18f), 0.57f, 0.68f, 0.028f, -0.008f, fit.Dark).Trim(trim, 0.01f, Edges.End);
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber.Lit(-0.35f), 0.16f, 1.12f, 0.044f);
        Toe(upper, boots.Lit(-0.4f), 0.13f);
        upper.Band(fit.Hide, 0.6f, 0.72f).Buckle(fit.Brass, 0.14f, new Vector2(0, 0.66f), new Vector2(0.026f, 0.024f));
        Tread(sole);
    }

    // A long open coat with its sleeves rolled up, a printed shirt, loose trousers with a chain and sneakers.
    private void Drifter(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint coat = fit.Part(0);
        Paint shirt = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint shoes = fit.Part(4);
        Paint lining = trim.Lit(-0.35f);

        Sheet inner = tailor.Top(shirt, body.Belt - 0.075f, 0.008f, 0.032f, 0.006f);
        tailor.Neckline(inner, 0.05f, 0.07f, 2, shirt.Lit(-0.3f), 0.01f);
        inner.Band(coat, body.Bust - 0.085f, body.Bust - 0.045f).Band(coat, body.Bust - 0.112f, body.Bust - 0.1f).Chevrons(coat, 0, new Vector2(0, body.Bust + 0.012f), 0.07f).Trim(shirt.Lit(-0.25f), 0.012f, Edges.Start);

        tailor.Belt(fit.Leather, fit.Steel, body.Belt - 0.03f, 0.036f, 0.009f, 0.014f, -0.03f);

        Sheet jacket = tailor.Jacket(coat, lining, body.Belt - 0.004f, 0.21f, 0.18f, 0.018f, 0);
        jacket.Ring(body.Bust + 0.066f).Seam(0.5f, [new(-0.012f, body.Bust + 0.066f), new(-0.012f, body.Belt)], false, 0.5f).Seam(0.5f, [new(0.012f, body.Bust + 0.066f), new(0.012f, body.Belt)], false, 0.5f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            jacket.Seam(anchor, [new(side * 0.2f, body.Bust + 0.03f), new(side * 0.19f, body.Belt)], true, 0.5f);
            jacket.Line(trim, anchor, 0.01f, [new(side * 0.125f, body.Bust + 0.06f), new(side * 0.145f, body.Bust - 0.03f), new(side * 0.22f, body.Bust - 0.07f)], false).Stud(fit.Steel, anchor, new Vector2(side * 0.114f, body.Collar - 0.05f), 0.007f);
        }

        jacket.Teeth(fit.Steel, coat.Lit(-0.65f), 0.015f);
        Sheet tails = tailor.Skirt(coat, lining, body.Belt + 0.004f, 0.47f, 0.085f, (0.115f, 0.15f), 0, 0.004f);
        tails.Seam(0.5f, [new(0, 0), new(0, 1)], false, 0.7f).Trim(trim, 0.02f, Edges.End).Teeth(fit.Steel, coat.Lit(-0.65f), 0.015f);

        foreach (float turn in new[] { 0.24f, 0.76f })
        {
            tails.Pocket(turn, new Vector2(0, 0.26f), new Vector2(0.09f, 0.24f), coat.Lit(0.14f)).Stud(fit.Steel, turn, new Vector2(0, 0.17f), 0.007f);
        }

        Sheet sleeve = tailor.Sleeves(coat, 0.6f, 0.015f, 0.018f, lining);
        sleeve.Ring(0.05f).Trim(lining, 0.042f, Edges.End).Stitches(trim, 0, 0, [new(-0.12f, 0.525f), new(0.12f, 0.525f)], false).Line(trim, 0, 0.01f, [new(0, 0.06f), new(0, 0.5f)], false);
        tailor.Collar(coat, lining, 0.075f, 0.05f, 0.17f, 0.022f).Trim(trim, 0.008f, Edges.End).Stud(fit.Steel, 0.14f, new Vector2(0, 0.6f), 0.007f).Stud(fit.Steel, 0.86f, new Vector2(0, 0.6f), 0.007f);
        Sheet legs = tailor.Trousers(cloth, 1.06f, new Profile((-0.1f, 0.006f), (0.05f, 0.012f), (0.25f, 0.02f), (0.5f, 0.032f), (0.75f, 0.046f), (0.92f, 0.062f), (1.06f, 0.058f)));
        Cargo(fit, legs, cloth);
        legs.Trim(cloth.Lit(-0.35f), 0.024f, Edges.End).Seam(0, [new(0, 0.12f), new(0, 0.95f)], true, 0.3f);

        for (int link = 0; link <= 12; link++)
        {
            float share = link / 12f;
            legs.Stud(fit.Steel, 0.16f, new Vector2(Mathf.Lerp(-0.05f, 0.09f, share), 0.05f + (0.14f * MathF.Sin(MathF.PI * share))), link % 2 == 0 ? 0.0062f : 0.0045f);
        }

        tailor.Gloves(fit.Leather, 0.84f, fit.Leather, null, 0.006f, 0.004f, hand => hand.Trim(trim, 0.007f, Edges.End)).Band(shirt, 0.868f, 0.947f).Chevrons(coat, 0, new Vector2(0, 0.907f), 0.028f, true).Ring(0.858f, 0.5f).Ring(0.957f, 0.5f);
        (Sheet upper, Sheet sole) = tailor.Shoes(shoes, fit.Piping, 0.15f, 1.16f, 0.044f);
        Toe(upper, shirt, 0.17f);
        upper.Laces(trim, fit.Steel, 0, new Vector2(0.026f, 0.5f), new Vector2(0.026f, 0.92f), 3, 0.008f);

        foreach (float place in new[] { -0.02f, 0.004f, 0.028f })
        {
            upper.Line(coat, 0.27f, 0.011f, [new(place - 0.012f, 0.06f), new(place + 0.012f, 0.62f)], false).Line(coat, 0.73f, 0.011f, [new(-place + 0.012f, 0.06f), new(-place - 0.012f, 0.62f)], false);
        }

        Tread(sole);
    }

    // Pockets on the sides of the thighs, the seams beside them and patches on the knees.
    private void Cargo(Fitting fit, Sheet legs, Paint cloth)
    {
        legs.Seam(0.25f, [new(0, -0.08f), new(0, 1)], false, 0.45f).Seam(0.5f, [new(0, -0.08f), new(0, 1)], false, 0.4f);
        legs.Pocket(0.26f, new Vector2(0, 0.28f), new Vector2(0.105f, 0.18f), cloth.Lit(0.16f)).Stud(fit.Steel, 0.26f, new Vector2(-0.03f, 0.235f), 0.006f).Stud(fit.Steel, 0.26f, new Vector2(0.03f, 0.235f), 0.006f);
        legs.Seam(0.09f, [new(-0.03f, -0.07f), new(0.004f, 0.02f), new(0.05f, 0.05f)], true, 0.6f);
        legs.Seam(0.02f, [new(-0.06f, 0.41f), new(0, 0.395f), new(0.06f, 0.41f)], true, 0.5f).Seam(0.02f, [new(-0.06f, 0.6f), new(0, 0.615f), new(0.06f, 0.6f)], true, 0.5f);
    }

    private void Pouch(Tailor tailor, Paint paint, float turn, float height, Vector2 size)
    {
        float off = tailor.Worn(height) + 0.034f;
        float half = size.X * 0.5f / tailor.Girth(height, off);
        Sheet pouch = tailor.Patch(tailor.Trunk, paint, (height - (size.Y * 0.5f), height + (size.Y * 0.5f)), turn, half, off, 0.034f);
        float lid = height + (size.Y * 0.02f);
        pouch.Shadow(lid, lid - 0.022f, 0.8f).Light((_, along, _) => along > lid ? 0.16f : 0).Ring(lid, 0.8f).Stud(tailor.Fit.Brass, turn, new Vector2(0, lid + 0.007f), 0.0065f).Trim(paint.Lit(-0.35f), 0.005f, Edges.Start | Edges.End | Edges.Sides, 0.8f);
    }

    private void Toe(Sheet upper, Paint paint, float reach)
    {
        upper.Cover(paint, (_, along, turn) => (reach - (0.09f * along) - MathF.Abs(turn)) * 0.32f);
        upper.Light((_, along, turn) => -0.75f * MathF.Exp(-MathF.Pow((reach - (0.09f * along) - MathF.Abs(turn)) * 0.32f / 0.0026f, 2)));
        upper.Dab(0.3f, 0, new Vector2(0, 0.42f), new Vector2(0.032f, 0.2f));
        upper.Seam(0.5f, [new(-0.04f, 0.04f), new(-0.03f, 0.5f), new(-0.034f, 0.95f)], true, 0.5f).Seam(0.5f, [new(0.04f, 0.04f), new(0.03f, 0.5f), new(0.034f, 0.95f)], true, 0.5f);
    }

    private void Tread(Sheet sole)
        => sole.Ribs(-0.02f, 0.62f, 0.014f, 0.45f);
}
