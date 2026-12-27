namespace Markwardt.ActionSim;

/// <summary>The outfits a player can pick from. Each is a list of garments for the tailor and of what is sewn and painted onto them, so a new one needs no new shapes.</summary>
internal sealed class OutfitBook
{
    /// <summary>Lays out every outfit.</summary>
    public OutfitBook()
        => All =
        [
            new("Wayfarer", Fashion.Masculine, [new("Jacket", Dye.Azure), new("Shirt", Dye.Cream), new("Trousers", Dye.Navy), new("Trim", Dye.Gold), new("Boots", Dye.Brown)], 3, Wayfarer) { IsBasic = true },
            new("Vanguard", Fashion.Masculine, [new("Plate", Dye.Silver), new("Tabard", Dye.Crimson), new("Mail", Dye.Slate), new("Trim", Dye.Gold), new("Greaves", Dye.Charcoal)], 3, Vanguard),
            new("Arcanist", Fashion.Feminine, [new("Robe", Dye.Violet), new("Lining", Dye.Cream), new("Sash", Dye.Gold), new("Trim", Dye.Cyan), new("Shoes", Dye.Plum)], 3, Arcanist),
            new("Brawler", Fashion.Masculine, [new("Vest", Dye.Scarlet), new("Shirt", Dye.Charcoal), new("Trousers", Dye.Cream), new("Sash", Dye.Gold), new("Wraps", Dye.White)], 3, Brawler) { IsBasic = true },
            new("Cadet", Fashion.Masculine, [new("Coat", Dye.Navy), new("Trousers", Dye.White), new("Trim", Dye.Gold), new("Gloves", Dye.White), new("Boots", Dye.Black)], 2, Cadet),
            new("Dancer", Fashion.Feminine, [new("Top", Dye.Rose), new("Skirt", Dye.White), new("Stockings", Dye.Plum), new("Ribbon", Dye.Gold), new("Shoes", Dye.Crimson)], 3, Dancer),
            new("Ranger", Fashion.Masculine, [new("Tunic", Dye.Tan), new("Cloak", Dye.Forest), new("Leggings", Dye.Charcoal), new("Trim", Dye.Orange), new("Boots", Dye.Brown)], 3, Ranger),
            new("Drifter", Fashion.Masculine, [new("Coat", Dye.Crimson), new("Shirt", Dye.White), new("Trousers", Dye.Charcoal), new("Trim", Dye.Gold), new("Shoes", Dye.Slate)], 3, Drifter),
            new("Neighbor", Fashion.Masculine, [new("Waistcoat", Dye.Moss), new("Shirt", Dye.Cream), new("Trousers", Dye.Brown), new("Scarf", Dye.Rust), new("Boots", Dye.Tan)], 3, Neighbor) { IsBasic = true },
            new("Apron", Fashion.Masculine, [new("Apron", Dye.Oat), new("Waistcoat", Dye.Rust), new("Shirt", Dye.Cream), new("Trousers", Dye.Slate), new("Shoes", Dye.Brown)], 1, Apron),
            new("Oilskin", Fashion.Masculine, [new("Coat", Dye.Ochre), new("Jersey", Dye.Mist), new("Trousers", Dye.Slate), new("Trim", Dye.Brown), new("Boots", Dye.Charcoal)], 1, Oilskin),
            new("Stationmaster", Fashion.Masculine, [new("Coat", Dye.Navy), new("Waistcoat", Dye.Mist), new("Trousers", Dye.Charcoal), new("Buttons", Dye.Tan), new("Shoes", Dye.Black)], 3, Stationmaster),
            new("Traveling Coat", Fashion.Masculine, [new("Coat", Dye.Teal), new("Shirt", Dye.Cream), new("Trousers", Dye.Charcoal), new("Trim", Dye.Gold), new("Leather", Dye.Brown)], 3, TravelingCoat),
            new("Outsider", Fashion.Masculine, [new("Coat", Dye.Charcoal), new("Layers", Dye.Slate), new("Strip", Dye.Cyan), new("Gloves", Dye.Black), new("Boots", Dye.Black)], 2, Outsider) { IsOffered = false },
            new("Commander", Fashion.Masculine, [new("Coat", Dye.Black), new("Layers", Dye.Charcoal), new("Strip", Dye.Azure), new("Gloves", Dye.Black), new("Boots", Dye.Black)], 2, Commander) { IsOffered = false },
            new("Pinafore", Fashion.Feminine, [new("Pinafore", Dye.Rust), new("Blouse", Dye.Cream), new("Stockings", Dye.Charcoal), new("Ribbon", Dye.Teal), new("Boots", Dye.Brown)], 3, Pinafore) { IsBasic = true },
            new("Breeze", Fashion.Feminine, [new("Top", Dye.White), new("Skirt", Dye.Teal), new("Stockings", Dye.Slate), new("Kerchief", Dye.Coral), new("Shoes", Dye.Oat)], 3, Breeze) { IsBasic = true },
            new("Rambler", Fashion.Feminine, [new("Jacket", Dye.Plum), new("Tunic", Dye.Oat), new("Leggings", Dye.Charcoal), new("Trim", Dye.Ochre), new("Boots", Dye.Brown)], 3, Rambler) { IsBasic = true }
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

    // What people wear in a town by a lake: a waistcoat over a shirt with its sleeves rolled up, a scarf, and trousers turned up over worn boots, with a patch on one knee.
    private void Neighbor(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint scarf = fit.Part(3);
        Shirt(tailor, fit.Part(1));
        Waistcoat(tailor, fit.Part(0), fit.Part(1).Lit(-0.35f));
        Slacks(tailor, fit.Part(2), fit.Part(0).Lit(0.2f));
        Workboots(tailor, fit.Part(4).Toned(0.8f), fit.Hide.Lit(-0.3f));

        (Sheet coils, Sheet end) = tailor.Scarf(scarf, 0.029f, 1, 0.25f);
        coils.Ribs(0, 1, 0.02f, 0.1f);
        float hem = body.Collar - 0.262f;
        end.Band(scarf.Lit(0.45f), hem + 0.034f, hem + 0.046f).Band(scarf.Lit(0.45f), hem + 0.056f, hem + 0.062f);

        foreach (float across in new[] { -0.026f, -0.013f, 0, 0.013f, 0.026f })
        {
            end.Line(scarf.Lit(-0.5f), 0.056f, 0.0035f, [new(across, hem), new(across, hem + 0.024f)], false);
        }
    }

    // The clothes of the town under a long apron: a bib that hangs from the neck, pockets, a cloth tucked in at the side and a bow behind.
    private void Apron(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint apron = fit.Part(0);
        Paint vest = fit.Part(1);
        Paint hem = apron.Lit(-0.32f);
        Shirt(tailor, fit.Part(2));
        Waistcoat(tailor, vest, fit.Part(2).Lit(-0.35f));
        Slacks(tailor, fit.Part(3), null);
        Workboots(tailor, fit.Part(4), fit.Hide.Lit(-0.3f));

        float waist = body.Belt + 0.05f;
        float top = body.Bust + 0.055f;
        float off = Enumerable.Range(0, 9).Max(step => tailor.Worn(Mathf.Lerp(waist, top, step / 8f), 0.07f)) + 0.012f;
        float half = 0.112f / tailor.Girth(body.Bust, off);
        Sheet bib = fit.Sculpt.Wrap(new Shell(tailor.Trunk, waist - 0.02f, top, 12, 14, apron)
        {
            Span = height => (-half * Mathf.Lerp(1.25f, 0.92f, Mathf.InverseLerp(waist, top, height)), half * Mathf.Lerp(1.25f, 0.92f, Mathf.InverseLerp(waist, top, height))),
            Ease = (_, _) => off,
            Thickness = 0.007f
        });
        bib.Trim(hem, 0.012f, Edges.End | Edges.Sides).Pocket(0, new Vector2(0.028f, body.Bust - 0.045f), new Vector2(0.082f, -0.07f)).Line(vest.Lit(-0.2f), 0, 0.007f, [new(0.05f, body.Bust - 0.045f), new(0.047f, body.Bust + 0.022f)], false);
        bib.Crease(0, new Vector2(-0.07f, body.Bust - 0.01f), new Vector2(-0.03f, waist), 0.013f, 0.34f, 0.006f).Crease(0, new Vector2(0.085f, body.Bust - 0.1f), new Vector2(0.05f, waist), 0.012f, -0.34f, 0.006f);
        tailor.Sling(apron, [(0.105f, top - 0.016f), (0.17f, body.Collar - 0.024f), (0.25f, body.Collar + 0.004f), (0.36f, body.Collar + 0.01f), (0.5f, body.Collar), (0.64f, body.Collar + 0.01f), (0.75f, body.Collar + 0.004f), (0.83f, body.Collar - 0.024f), (0.895f, top - 0.016f)], 0.022f, 0.006f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            bib.Stud(fit.Brass, anchor, new Vector2(side * 0.088f, top - 0.014f), 0.008f);
        }

        Sheet front = tailor.Skirt(apron, apron.Lit(-0.4f), body.Belt + 0.05f, 0.5f, 0.05f, ease: 0.016f, reach: (0.3f, 0.29f));
        front.Trim(hem, 0.015f, Edges.End | Edges.Sides).Seam(0, [new(0, 0.2f), new(0, 0.48f)], false, 0.5f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            front.Pocket(0, new Vector2(side * 0.082f, 0.32f), new Vector2(0.14f, 0.26f)).Stud(fit.Brass, 0, new Vector2(side * 0.018f, 0.2f), 0.005f).Stud(fit.Brass, 0, new Vector2(side * 0.146f, 0.2f), 0.005f);
        }

        Sheet tie = tailor.Band(apron, body.Belt + 0.045f, 0.034f, 0.008f);
        tie.Crease(0.1f, new Vector2(-0.1f, 0.3f), new Vector2(0.1f, 0.6f), 0.008f, 0.4f).Crease(0.35f, new Vector2(-0.1f, 0.6f), new Vector2(0.1f, 0.4f), 0.008f, 0.4f).Crease(0.7f, new Vector2(-0.1f, 0.4f), new Vector2(0.1f, 0.6f), 0.008f, 0.4f);
        Vector3 knot = tailor.Trunk.At(body.Belt + 0.045f, 0.5f, tailor.Worn(body.Belt + 0.045f) + 0.012f);
        fit.Bow(apron, Bind.To(BodyBone.Hips), knot, 0.19f, Vector3.Forward);
        tailor.Ribbon(apron, BodyBone.Hips, knot, knot + new Vector3(0.05f, -0.3f, -0.07f), 0.042f, null, -0.012f).Trim(hem, 0.006f, Edges.End);
        tailor.Ribbon(apron, BodyBone.Hips, knot, knot + new Vector3(-0.035f, -0.24f, -0.075f), 0.042f, null, -0.012f).Trim(hem, 0.006f, Edges.End);

        // The cloth hangs over the band at the right hip.
        Sheet cloth = tailor.Panel(vest.Lit(0.35f), vest.Lit(-0.3f), body.Belt + 0.064f, body.Crotch - 0.12f, 0.79f, new Vector2(0.085f, 0.12f), 0.016f, 0.03f, -0.02f);
        cloth.Band(fit.Piping, 0.72f, 0.76f).Band(fit.Piping, 0.8f, 0.86f).Crease(0.79f, new Vector2(0.012f, 0), new Vector2(0.02f, 1), 0.012f, 0.45f).Crease(0.79f, new Vector2(-0.02f, 0), new Vector2(-0.034f, 1), 0.012f, -0.4f).Trim(vest.Lit(-0.2f), 0.005f, Edges.End);
    }

    // A short coat of waxed cloth closed with clasps over a knitted jersey, and boots up to the knees with their tops folded over.
    private void Oilskin(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint coat = fit.Part(0) with { Gloss = 0.28f };
        Paint jersey = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint boots = fit.Part(4) with { Gloss = 0.35f };
        Paint lining = trim.Lit(-0.25f);
        Paint seam = coat.Lit(-0.42f);

        tailor.Top(jersey, body.Belt - 0.02f, 0.003f);
        tailor.Collar(jersey, jersey.Lit(-0.4f), 0.05f, 0.004f, 0, 0, 0.007f).Ribs(0, 1, 0.012f, 0.05f).Trim(jersey.Lit(-0.25f), 0.006f, Edges.End);
        Sheet legs = tailor.Trousers(cloth, 0.66f, new Profile((-0.1f, 0.006f), (0.15f, 0.02f), (0.4f, 0.024f), (0.5f, 0.012f), (0.66f, 0.008f)));
        legs.Seam(0.25f, [new(0, -0.08f), new(0, 0.66f)], false, 0.45f).Rumple(0.02f, new Vector2(0, 0.4f), new Vector2(0.03f, 0.05f), 3, 0.12f, 0.1f, 0.3f);

        float hem = body.Crotch - 0.05f;
        Sheet sheet = tailor.Top(coat, hem, 0.024f, 0.07f, 0.011f, body.Collar - 0.006f);

        // The flap over the front lies toward one side, with a clasp on a tab of leather every hand's width.
        sheet.Area(coat.Lit(0.1f), 0, [new(-0.052f, body.Collar), new(0.03f, body.Collar), new(0.03f, hem), new(-0.052f, hem)]).Seam(0, [new(-0.052f, body.Collar), new(-0.052f, hem)], false, 1).Seam(0, [new(0.03f, body.Collar), new(0.03f, hem)], false, 0.6f);
        sheet.Shadow(body.Belt - 0.08f, body.Belt - 0.02f, 0.1f);

        for (int clasp = 0; clasp < 4; clasp++)
        {
            float height = body.Bust + 0.055f - (clasp * 0.118f);
            sheet.Line(trim, 0, 0.018f, [new(-0.084f, height), new(-0.012f, height)], false).Buckle(fit.Steel, 0, new Vector2(-0.05f, height), new Vector2(0.024f, 0.024f)).Stud(fit.Steel, 0, new Vector2(-0.02f, height), 0.0045f);
        }

        // A yoke against the rain, laid over the shoulders.
        sheet.Ring(body.Bust + 0.052f, 1).Ring(body.Bust + 0.06f, 0.35f).Seam(0.5f, [new(0, body.Bust + 0.05f), new(0, hem)], false, 0.7f);
        sheet.Trim(seam, 0.012f, Edges.Start).Ring(hem + 0.026f, 0.45f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Pocket(anchor, new Vector2(side * 0.158f, body.Belt - 0.085f), new Vector2(0.115f, -0.1f), coat.Lit(-0.12f)).Stud(fit.Steel, anchor, new Vector2(side * 0.158f, body.Belt - 0.052f), 0.006f);
            sheet.Seam(anchor, [new(side * 0.25f, body.Bust + 0.04f), new(side * 0.24f, body.Waist), new(side * 0.28f, hem)], true, 0.5f);
            sheet.Dab(0.3f, anchor, new Vector2(side * 0.1f, body.Bust - 0.02f), new Vector2(0.03f, 0.05f)).Dab(0.22f, anchor, new Vector2(side * 0.19f, body.Belt), new Vector2(0.02f, 0.07f));
        }

        Sheet sleeve = tailor.Sleeves(coat, 0.9f, 0.021f, 0.012f, lining);
        sleeve.Ring(0.06f, 0.8f).Seam(0.5f, [new(0, 0.06f), new(0, 0.9f)], false, 0.5f).Trim(seam, 0.01f, Edges.End).Band(trim, 0.77f, 0.805f).Buckle(fit.Steel, 0, new Vector2(0, 0.7875f), new Vector2(0.026f, 0.024f)).Dab(0.25f, 0.08f, new Vector2(0, 0.3f), new Vector2(0.02f, 0.14f));
        tailor.Collar(trim, coat, 0.052f, 0.04f, 0.13f, 0.012f, 0.026f).Ribs(0, 1, 0.006f, 0.12f).Trim(trim.Lit(-0.35f), 0.006f, Edges.End | Edges.Sides);

        tailor.Hose(boots, 0.5f, 1, 0.018f, 0.004f).Rumple(0, new Vector2(0, 0.9f), new Vector2(0.05f, 0.05f), 4, 0.1f, 0.1f, 0.5f).Rumple(0.5f, new Vector2(0, 0.9f), new Vector2(0.05f, 0.05f), 4, 0.1f, 0.1f, 0.5f).Dab(0.35f, 0.08f, new Vector2(0, 0.74f), new Vector2(0.014f, 0.13f));
        tailor.Cuffs(boots.Lit(0.22f), 0.46f, 0.58f, 0.03f, true, 0.01f).Stitches(fit.Hide, 0, 0, [new(-0.2f, 0.565f), new(0.2f, 0.565f)], false);
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber.Lit(-0.45f), 0.17f, 1.18f, 0.044f);
        Toe(upper, boots.Lit(-0.25f), 0.15f);
        upper.Band(trim, 0.6f, 0.7f);
        Tread(sole);
    }

    // A dark uniform coat down to the knees that has been brushed for many years: two rows of buttons, wide lapels, a watch on its chain.
    private void Stationmaster(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint coat = fit.Part(0).Toned(0.72f);
        Paint vest = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint brass = fit.Part(3) with { Gloss = 0.3f };
        Paint shoes = fit.Part(4) with { Gloss = 0.35f };
        Paint worn = coat.Lit(0.16f);
        Paint lining = vest.Lit(-0.4f);

        Sheet shirt = tailor.Top(fit.Piping, body.Belt + 0.1f, 0.002f);
        shirt.Area(vest, 0, [new(-0.2f, body.Bust - 0.01f), new(0, body.Bust - 0.06f), new(0.2f, body.Bust - 0.01f), new(0.2f, body.Belt), new(-0.2f, body.Belt)]);
        tailor.Collar(fit.Piping, fit.Piping.Lit(-0.3f), 0.036f, 0.004f, 0.05f, 0.01f, 0.006f);

        // A knotted tie under the collar.
        float knot = body.Collar - 0.026f;
        shirt.Area(vest.Lit(-0.45f), 0, [new(-0.018f, knot), new(0.018f, knot), new(0.03f, body.Bust - 0.04f), new(-0.03f, body.Bust - 0.04f)]).Crease(0, new Vector2(-0.002f, knot), new Vector2(-0.008f, body.Bust - 0.04f), 0.008f, 0.4f);
        tailor.Plate(vest.Lit(-0.45f), knot - 0.004f, new Vector2(0.04f, 0.034f), 0.012f).Crease(0, new Vector2(-0.006f, 0), new Vector2(-0.002f, 1), 0.007f, 0.5f);

        Sheet legs = tailor.Trousers(cloth, 1.05f, new Profile((-0.1f, 0.006f), (0.1f, 0.012f), (0.45f, 0.02f), (0.8f, 0.026f), (1.05f, 0.036f)));
        legs.Seam(0, [new(0, 0.1f), new(0, 1.04f)], true, 0.5f).Line(brass.Lit(-0.25f), 0.25f, 0.009f, [new(0, -0.08f), new(0, 1.04f)], false).Trim(cloth.Lit(-0.35f), 0.012f, Edges.End);

        // The coat is cut to the waist and closed across the front; the tails part from there.
        float low = body.Belt - 0.01f;
        Sheet sheet = tailor.Jacket(coat, lining, low, 0.0f, 0.125f, 0.017f, 0.004f);
        sheet.Seam(0.5f, [new(0, body.Collar), new(0, low)], false, 0.6f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            // The lapel turns back from the collar to a point above the first button.
            Vector2[] lapel = [new(side * 0.02f, body.Collar + 0.01f), new(side * 0.094f, body.Collar - 0.022f), new(side * 0.112f, body.Bust + 0.052f), new(side * 0.08f, body.Bust + 0.044f), new(side * 0.012f, body.Bust - 0.1f), new(side * 0.002f, body.Bust - 0.1f)];
            sheet.Area(worn, anchor, lapel).Line(coat.Lit(-0.55f), anchor, 0.004f, lapel[1..5], false).Stitches(worn.Lit(0.25f), anchor, side * -0.006f, lapel[2..5], false);
            sheet.Seam(0.5f, [new(side * 0.075f, body.Collar - 0.04f), new(side * 0.05f, body.Waist), new(side * 0.055f, low)], true, 0.6f);
            sheet.Seam(anchor, [new(side * 0.2f, body.Bust + 0.03f), new(side * 0.18f, body.Waist), new(side * 0.2f, low)], true, 0.5f);

            for (int row = 0; row < 3; row++)
            {
                sheet.Stud(brass, anchor, new Vector2(side * (0.066f - (row * 0.006f)), body.Bust - 0.062f - (row * 0.068f)), 0.0105f).Stud(brass.Lit(0.35f), anchor, new Vector2((side * (0.066f - (row * 0.006f))) - 0.002f, body.Bust - 0.06f - (row * 0.068f)), 0.004f);
            }
        }

        sheet.Line(coat.Lit(-0.6f), 0, 0.004f, [new(0.012f, body.Bust - 0.1f), new(0.014f, low)], false);

        // A chain from the second button into the pocket the watch is in.
        sheet.Pocket(0, new Vector2(-0.142f, body.Waist - 0.03f), new Vector2(0.05f, -0.03f));

        for (int link = 0; link <= 14; link++)
        {
            float share = link / 14f;
            sheet.Stud(link % 2 == 0 ? brass.Lit(0.25f) : brass.Lit(-0.3f), 0, new Vector2(Mathf.Lerp(-0.06f, -0.138f, share), body.Bust - 0.13f - (0.032f * share) - (0.034f * MathF.Sin(MathF.PI * share))), link % 2 == 0 ? 0.0048f : 0.0036f);
        }

        Sheet tails = tailor.Skirt(coat, lining, body.Belt + 0.006f, 0.52f, 0.06f, (0.004f, 0.036f), 0, 0.003f);
        tails.Seam(0.5f, [new(0, 0), new(0, 1)], false, 0.9f).Trim(coat.Lit(-0.35f), 0.012f, Edges.End | Edges.Sides).Stud(brass, 0.5f, new Vector2(0.05f, 0.05f), 0.009f).Stud(brass, 0.5f, new Vector2(-0.05f, 0.05f), 0.009f);

        foreach (float turn in new[] { 0.2f, 0.8f })
        {
            tails.Area(worn, turn, [new(-0.06f, 0.16f), new(0.06f, 0.16f), new(0.06f, 0.27f), new(-0.06f, 0.27f)]).Seam(turn, [new(-0.06f, 0.16f), new(-0.06f, 0.27f), new(0.06f, 0.27f), new(0.06f, 0.16f)], false, 0.8f);
        }

        Sheet sleeve = tailor.Sleeves(coat, 0.95f, 0.01f, 0.01f, lining);
        sleeve.Ring(0.05f).Seam(0.5f, [new(0, 0.06f), new(0, 0.95f)], false, 0.5f).Band(worn, 0.8f, 0.96f).Ring(0.8f, 0.9f).Band(brass.Lit(-0.2f), 0.775f, 0.785f).Band(brass.Lit(-0.2f), 0.752f, 0.762f).Stud(brass, 0.42f, new Vector2(0, 0.845f), 0.007f).Stud(brass, 0.42f, new Vector2(0, 0.9f), 0.007f);
        tailor.Cuffs(fit.Piping, 0.93f, 0.985f, 0.007f);
        tailor.Pauldrons(coat, -0.19f, 0.07f, 0.008f, 0.12f).Trim(brass.Lit(-0.2f), 0.007f, Edges.End | Edges.Sides).Stud(brass, 0, new Vector2(0, -0.1f), 0.007f);
        tailor.Collar(coat, coat.Lit(-0.3f), 0.05f, 0.038f, 0.12f, -0.006f, 0.014f).Trim(worn, 0.006f, Edges.End);

        (Sheet upper, Sheet sole) = tailor.Shoes(shoes, fit.Rubber.Lit(-0.6f), 0.14f, 1, 0.034f);
        Toe(upper, shoes.Lit(0.12f), 0.12f);
        upper.Laces(fit.Dark, fit.Steel, 0, new Vector2(0.018f, 0.56f), new Vector2(0.02f, 0.94f), 3, 0.005f);
        Tread(sole);
    }

    // What somebody wears who will not be home tomorrow: a long open coat with a mantle over the shoulders and a high collar, straps, gloves, a satchel and tall boots.
    private void TravelingCoat(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint coat = fit.Part(0);
        Paint shirt = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint leather = fit.Part(4) with { Gloss = 0.12f };
        Paint dark = leather.Lit(-0.4f);
        Paint lining = trim.Lit(-0.5f);
        Paint edge = coat.Lit(-0.42f);

        // A quilted vest that is laced over a shirt.
        Sheet inner = tailor.Top(shirt, body.Belt - 0.03f, 0.005f);
        tailor.Neckline(inner, 0.07f, 0.06f, 1.25f, shirt.Lit(-0.32f), 0.009f);
        Sheet vest = tailor.Top(leather.Lit(-0.1f), body.Belt - 0.045f, 0.012f, 0.016f, 0.006f, body.Bust + 0.052f);
        vest.Quilt(0.03f, 0.35f).Laces(shirt, fit.Brass, 0, new Vector2(0.016f, body.Belt + 0.03f), new Vector2(0.024f, body.Bust + 0.034f), 6, 0.0055f).Trim(trim, 0.01f, Edges.End).Trim(dark, 0.012f, Edges.Start);

        // Two belts, the lower one aslant with a pouch on it.
        tailor.Belt(leather, trim, body.Belt - 0.002f, 0.042f);
        tailor.Belt(dark, fit.Steel, body.Belt - 0.045f, 0.026f, 0.011f, -0.034f, 0.06f);
        Pouch(tailor, leather, 0.86f, body.Belt - 0.045f, new Vector2(0.074f, 0.084f));

        Sheet jacket = tailor.Jacket(coat, lining, body.Belt - 0.004f, 0.19f, 0.2f, 0.02f, 0.002f);
        jacket.Seam(0.5f, [new(0, body.Collar), new(0, body.Belt)], false, 0.6f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            jacket.Seam(0.5f, [new(side * 0.09f, body.Bust + 0.05f), new(side * 0.06f, body.Waist), new(side * 0.075f, body.Belt)], true, 0.6f);
            jacket.Seam(anchor, [new(side * 0.22f, body.Bust + 0.03f), new(side * 0.2f, body.Belt)], true, 0.5f);

            // Tabs with buttons along both edges.
            foreach (float height in new[] { body.Bust - 0.045f, body.Bust - 0.125f, body.Bust - 0.205f })
            {
                jacket.Line(leather, anchor, 0.016f, [new(side * 0.115f, height), new(side * 0.158f, height)], false).Stud(trim, anchor, new Vector2(side * 0.151f, height), 0.0058f);
            }
        }

        jacket.Trim(edge, 0.022f, Edges.Sides).Trim(trim, 0.012f, Edges.Sides);
        Sheet tails = tailor.Skirt(coat, lining, body.Belt + 0.006f, 0.37f, 0.1f, (0.105f, 0.15f), 0, 0.004f, turn => 0.045f * MathF.Max(-MathF.Cos(turn * MathF.Tau), 0));
        tails.Seam(0.5f, [new(0, 0.02f), new(0, 1)], false, 0.9f).Trim(edge, 0.036f, Edges.End | Edges.Sides).Trim(trim, 0.013f, Edges.End | Edges.Sides).Chevrons(trim, 0.5f, new Vector2(0, 0.7f), 0.09f, true);

        foreach (float turn in new[] { 0.24f, 0.76f })
        {
            tails.Pocket(turn, new Vector2(0, 0.24f), new Vector2(0.12f, 0.2f), coat.Lit(0.12f)).Stud(trim, turn, new Vector2(0, 0.165f), 0.0068f);
        }

        // Half a belt draws the coat in behind.
        jacket.Line(leather, 0.5f, 0.026f, [new(-0.075f, body.Waist - 0.025f), new(0.075f, body.Waist - 0.025f)], false).Stud(trim, 0.5f, new Vector2(-0.066f, body.Waist - 0.025f), 0.007f).Stud(trim, 0.5f, new Vector2(0.066f, body.Waist - 0.025f), 0.007f);

        Sheet sleeve = tailor.Sleeves(coat, 0.93f, 0.013f, 0.02f, lining);
        sleeve.Ring(0.05f).Seam(0.5f, [new(0, 0.06f), new(0, 0.93f)], false, 0.5f).Band(leather, 0.62f, 0.66f).Buckle(fit.Brass, 0.06f, new Vector2(0, 0.64f), new Vector2(0.026f, 0.026f));
        tailor.Cuffs(coat.Lit(0.12f), 0.79f, 0.93f, 0.034f, flare: 0.008f).Trim(trim, 0.011f, Edges.Start | Edges.End).Stud(trim, 0.4f, new Vector2(0, 0.83f), 0.006f).Stud(trim, 0.4f, new Vector2(0, 0.89f), 0.006f);
        tailor.Gloves(leather, 0.8f, leather, null, 0.006f, 0.004f, hand => hand.Band(dark, 0.3f, 0.44f).Stud(fit.Brass, 0, new Vector2(0, 0.37f), 0.004f)).Band(dark, 0.94f, 0.965f);

        // The strap of the satchel goes under the mantle, and the satchel hangs at the left hip over the coat.
        tailor.Strap(leather, -1, body.Belt - 0.055f, 0.034f, 0.008f).Trim(dark, 0.004f, Edges.Start | Edges.End).Buckle(fit.Brass, 0.04f, new Vector2(0, 0.5f), new Vector2(0.036f, 0.034f));
        Satchel(tailor, leather, trim);

        // The mantle: a short cape behind and a layer of the same cloth over each shoulder.
        Sheet cape = tailor.Cape(coat, lining, 0.36f, 0.33f, 0.2f);
        cape.Trim(edge, 0.032f, Edges.End | Edges.Sides).Trim(trim, 0.012f, Edges.End | Edges.Sides);
        tailor.Pauldrons(coat, -0.18f, 0.34f, 0.036f, 0.38f).Trim(edge, 0.03f, Edges.End | Edges.Sides).Trim(trim, 0.012f, Edges.End | Edges.Sides).Crease(0.12f, new Vector2(0, -0.1f), new Vector2(0.012f, 0.33f), 0.014f, 0.3f).Crease(-0.14f, new Vector2(0, -0.1f), new Vector2(-0.012f, 0.33f), 0.014f, -0.3f);
        tailor.Collar(coat, lining, 0.088f, 0.05f, 0.15f, 0.026f, 0.016f).Trim(edge, 0.018f, Edges.End | Edges.Sides).Trim(trim, 0.01f, Edges.End | Edges.Sides);
        tailor.Gem(trim, fit.Brass, body.Bust + 0.082f, 0.036f);

        Sheet legs = tailor.Trousers(cloth, 0.66f, new Profile((-0.1f, 0.006f), (0.15f, 0.014f), (0.45f, 0.018f), (0.66f, 0.008f)));
        legs.Seam(0.25f, [new(0, -0.08f), new(0, 0.6f)], false, 0.5f).Band(leather, 0.22f, 0.252f).Buckle(fit.Brass, 0.18f, new Vector2(0, 0.236f), new Vector2(0.028f, 0.026f));
        tailor.Hose(leather, 0.5f, 1, 0.014f, 0.006f).Seam(0.25f, [new(0, 0.52f), new(0, 1)], false, 0.6f).Band(dark, 0.72f, 0.755f).Band(dark, 0.84f, 0.875f).Buckle(fit.Brass, 0.14f, new Vector2(0, 0.7375f), new Vector2(0.028f, 0.026f)).Buckle(fit.Brass, 0.14f, new Vector2(0, 0.8575f), new Vector2(0.028f, 0.026f));
        tailor.Cuffs(leather.Lit(0.18f), 0.48f, 0.6f, 0.023f, true, 0.012f).Trim(trim, 0.01f, Edges.End).Trim(dark, 0.006f, Edges.Start);
        (Sheet upper, Sheet sole) = tailor.Shoes(leather, fit.Rubber.Lit(-0.5f), 0.165f, 1.12f, 0.044f);
        Toe(upper, dark, 0.14f);
        upper.Band(dark, 0.6f, 0.72f).Buckle(fit.Brass, 0.14f, new Vector2(0, 0.66f), new Vector2(0.028f, 0.026f));
        Tread(sole);
    }

    // The coat of those who come over the void: layer over layer of dark cloth that closes across the chest and falls to a hem that is longer on one side, with a single cold line along its edge.
    private void Outsider(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint coat = fit.Part(0);
        Paint layer = fit.Part(1).Toned(0.7f);
        Paint strip = fit.Part(2) with { Glow = 0.18f };
        Paint gloves = fit.Part(3) with { Gloss = 0.1f };
        Paint boots = fit.Part(4) with { Gloss = 0.22f };
        Paint inside = layer.Lit(-0.5f);
        Paint edge = coat.Lit(0.2f);

        tailor.Trousers(layer.Lit(-0.25f), 0.66f, new Profile((-0.1f, 0.006f), (0.15f, 0.012f), (0.66f, 0.008f)));
        tailor.Top(layer, body.Belt - 0.02f, 0.002f, top: body.Collar + 0.004f);
        tailor.Top(layer.Lit(-0.2f), body.Collar - 0.035f, 0.002f, top: fit.Body.Chin - 0.012f);

        // The layers below the waist, each longer and lighter than the one above it.
        Sheet under = tailor.Skirt(layer, inside, body.Belt + 0.01f, 0.36f, 0.075f, (0.02f, 0.085f), 0, 0.004f, turn => 0.06f * MathF.Max(-MathF.Cos(turn * MathF.Tau), 0));
        under.Trim(layer.Lit(0.2f), 0.012f, Edges.End | Edges.Sides).Seam(0.25f, [new(0, 0), new(0, 1)], false, 0.5f).Seam(0.75f, [new(0, 0), new(0, 1)], false, 0.5f);
        Sheet over = tailor.Skirt(coat, inside, body.Belt + 0.03f, 0.66f, 0.07f, (0.012f, 0.07f), 0, 0.008f, turn => 0.2f * MathF.Pow(0.5f + (0.5f * MathF.Sin((turn - 0.06f) * MathF.Tau)), 1.4f));
        over.Trim(edge, 0.012f, Edges.End | Edges.Sides).Seam(0.5f, [new(0, 0), new(0, 1)], false, 0.7f);

        float low = body.Belt + 0.02f;
        Sheet sheet = tailor.Top(coat, low, 0.017f, 0.004f, 0.009f, body.Collar - 0.01f);
        sheet.Seam(0.5f, [new(0, body.Collar), new(0, low)], false, 0.6f).Ring(body.Bust + 0.045f, 0.35f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Seam(0.5f, [new(side * 0.1f, body.Bust + 0.05f), new(side * 0.055f, body.Waist), new(side * 0.07f, low)], true, 0.55f);
        }

        // The front lies across the chest from the left shoulder to the right hip, and the cold line follows its edge down the hem.
        Vector2[] across = [new(0.13f, body.Collar - 0.03f), new(0.085f, body.Bust), new(0.015f, body.Waist), new(-0.055f, low)];
        sheet.Area(layer, 0, [new(0.13f, body.Collar), .. across, new(0.02f, low), new(0.075f, body.Waist), new(0.15f, body.Bust), new(0.18f, body.Collar - 0.03f)]).Seam(0, across, true, 1);
        (float Turn, float Height)[] way = [.. across.Select(place => (place.X / tailor.Girth(place.Y, 0.017f), place.Y))];
        tailor.Sling(strip, [(way[0].Turn + 0.02f, way[0].Height + 0.018f), .. way], 0.017f, 0.004f);
        tailor.Band(layer, body.Belt + 0.045f, 0.062f, 0.008f).Trim(edge, 0.007f, Edges.Start | Edges.End).Crease(0.1f, new Vector2(-0.1f, 0.3f), new Vector2(0.1f, 0.55f), 0.009f, 0.4f).Crease(0.62f, new Vector2(-0.1f, 0.6f), new Vector2(0.1f, 0.4f), 0.009f, 0.4f);
        tailor.Plate(strip, body.Belt + 0.045f, new Vector2(0.026f, 0.064f), 0.014f, way[^1].Turn);
        Sheet fall = tailor.Panel(strip, strip.Lit(-0.6f), body.Belt + 0.022f, 0.47f, way[^1].Turn, new Vector2(0.03f, 0.036f), 0.02f, 0.05f, 0.03f);
        fall.Trim(strip.Lit(-0.35f), 0.004f, Edges.Sides);

        Sheet sleeve = tailor.Sleeves(coat, 0.9f, 0.01f, 0.03f, inside);
        sleeve.Ring(0.05f).Seam(0.5f, [new(0, 0.06f), new(0, 0.9f)], false, 0.6f).Trim(edge, 0.012f, Edges.End);
        sleeve.Line(layer, 0, 0.022f, [new(0, 0.1f), new(0, 0.88f)], false).Seam(0, [new(-0.011f, 0.1f), new(-0.011f, 0.88f)], false, 0.5f).Seam(0, [new(0.011f, 0.1f), new(0.011f, 0.88f)], false, 0.5f);
        tailor.Gloves(gloves, 0.72f, gloves, gloves, 0.005f, 0.004f, hand =>
        {
            foreach (float place in new[] { -0.014f, 0, 0.014f })
            {
                hand.Seam(0, [new(place, 0.34f), new(place, 0.78f)], false, 0.55f);
            }
        }).Seam(0, [new(0, 0.72f), new(0, 1)], false, 0.5f);
        tailor.Pauldrons(coat, -0.17f, 0.2f, 0.022f, 0.34f).Trim(edge, 0.01f, Edges.End | Edges.Sides).Seam(0, [new(0, -0.16f), new(0, 0.2f)], false, 0.5f);

        // Two collars, the inner one tall enough to hide the chin.
        tailor.Collar(layer, inside, 0.092f, 0.018f, 0.03f, 0.004f, 0.012f).Trim(layer.Lit(0.2f), 0.007f, Edges.End);
        tailor.Collar(coat, inside, 0.082f, 0.055f, 0.14f, 0.02f, 0.02f).Trim(edge, 0.009f, Edges.End | Edges.Sides);

        tailor.Hose(boots, 0.48f, 1, 0.012f, 0.01f).Seam(0, [new(0, 0.5f), new(0, 1)], false, 0.7f).Trim(edge, 0.009f, Edges.Start).Band(layer, 0.7f, 0.725f).Band(layer, 0.8f, 0.825f);
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber.Lit(-0.7f), 0.15f, 1, 0.03f);
        Toe(upper, boots.Lit(0.14f), 0.11f);
        Tread(sole);
    }

    // The same coat under a short cape, for the one the others follow.
    private void Commander(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        Paint coat = fit.Part(0);
        Paint strip = fit.Part(2) with { Glow = 0.18f };
        Paint inside = fit.Part(1).Toned(0.7f).Lit(-0.5f);
        Paint edge = coat.Lit(0.24f);
        Outsider(tailor);
        Sheet cape = tailor.Cape(coat, inside, 0.4f, 0.34f, 0.2f, heft: 3);
        cape.Trim(edge, 0.02f, Edges.End | Edges.Sides).Trim(strip, 0.007f, Edges.End);
        tailor.Pauldrons(coat, -0.18f, 0.36f, 0.038f, 0.4f).Trim(edge, 0.02f, Edges.End | Edges.Sides).Trim(strip, 0.007f, Edges.End).Crease(0.12f, new Vector2(0, -0.1f), new Vector2(0.012f, 0.33f), 0.014f, 0.3f).Crease(-0.14f, new Vector2(0, -0.1f), new Vector2(-0.012f, 0.33f), 0.014f, -0.3f);
        tailor.Gem(strip, fit.Steel, tailor.Measures.Bust + 0.082f, 0.03f);
    }

    // A sleeveless dress on broad straps over a blouse with puffed sleeves, with a ribbon at its round collar and two pockets for whatever is found on the way.
    private void Pinafore(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint dress = fit.Part(0);
        Paint blouse = fit.Part(1);
        Paint hose = fit.Part(2);
        Paint ribbon = fit.Part(3);
        Paint boots = fit.Part(4) with { Gloss = 0.1f };
        Paint seam = dress.Lit(-0.35f);
        Paint thread = dress.Lit(0.4f);
        Paint button = blouse.Lit(-0.12f) with { Gloss = 0.2f };

        Sheet shirt = tailor.Top(blouse, body.Belt - 0.02f, 0.006f);
        shirt.Seam(0, [new(0.012f, body.Collar - 0.055f), new(0.012f, body.Bust)], false, 0.5f).Seam(0, [new(-0.012f, body.Collar - 0.055f), new(-0.012f, body.Bust)], false, 0.35f);
        shirt.Stud(blouse.Lit(-0.4f), 0, new Vector2(0, body.Bust + 0.075f), 0.0048f);
        Sheet sleeve = tailor.Sleeves(blouse, 0.36f, 0.01f, 0, blouse.Lit(-0.4f), 0.026f);
        sleeve.Gathers(0.35f, 0.14f, 0.024f, 0.4f).Gathers(-0.06f, 0.1f, 0.026f, 0.3f);
        tailor.Cuffs(blouse.Lit(-0.08f), 0.325f, 0.385f, 0.016f).Stitches(ribbon, 0, 0, [new(-0.2f, 0.355f), new(0.2f, 0.355f)], false);

        // The bodice is cut straight across below the collar, before and behind.
        float waist = body.Belt + 0.05f;
        float top = body.Bust + 0.05f;
        Sheet bodice = tailor.Top(dress, waist - 0.02f, 0.013f, 0, 0.007f, top);
        bodice.Trim(seam, 0.012f, Edges.End).Stitches(thread, 0, 0, [new(-0.3f, top - 0.018f), new(0.3f, top - 0.018f)], false);
        bodice.Seam(0, [new(0.017f, top), new(0.017f, waist)], false, 0.7f).Seam(0, [new(-0.017f, top), new(-0.017f, waist)], false, 0.4f).Seam(0.5f, [new(0, top), new(0, waist)], false, 0.6f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            bodice.Seam(anchor, [new(side * 0.085f, top), new(side * 0.075f, body.Bust - 0.04f), new(side * 0.058f, waist)], true, 0.6f).Seam(0.5f, [new(side * 0.085f, top), new(side * 0.056f, waist)], true, 0.5f);
        }

        for (int row = 0; row < 3; row++)
        {
            Button(tailor, button, top - 0.042f - (row * 0.056f), 0, 0.001f, 0.0075f);
        }

        // Each strap goes over its shoulder and ends under a button in front.
        foreach (int side in sides)
        {
            float On(float turn)
                => side > 0 ? turn : 1 - turn;
            Sheet strap = tailor.Sling(dress, [(On(0.095f), top - 0.026f), (On(0.105f), body.Bust + 0.095f), (On(0.15f), body.Collar - 0.032f), (On(0.25f), body.Collar - 0.022f), (On(0.36f), body.Collar - 0.032f), (On(0.4f), body.Bust + 0.095f), (On(0.405f), top - 0.026f)], 0.04f, 0.007f);
            strap.Stitches(thread, 0.5f, 0.0145f, [new(0, 0), new(0, 1)], false).Stitches(thread, 0.5f, -0.0145f, [new(0, 0), new(0, 1)], false);
            Button(tailor, button, top - 0.012f, On(0.097f), 0.0125f, 0.0095f);
        }

        tailor.Trousers(hose, 0.4f, new Profile((-0.1f, 0.006f), (0.4f, 0.006f)));
        tailor.Hose(hose, 0.34f, 1, 0.007f).Seam(0.5f, [new(0, 0.34f), new(0, 1)], false, 0.4f);
        Gathered(tailor.Skirt(blouse, blouse.Lit(-0.45f), body.Belt + 0.01f, 0.598f, 0.046f, ease: 0.004f, isLifted: true), 2, 40).Trim(blouse.Lit(-0.22f), 0.008f, Edges.End);
        Sheet skirt = tailor.Skirt(dress, dress.Lit(-0.5f), waist, 0.622f, 0.084f, ease: 0.008f, isLifted: true);
        Gathered(skirt, 0.5f, 26).Trim(seam, 0.014f, Edges.End).Ring(0.88f, 0.6f).Seam(0.25f, [new(0, 0), new(0, 1)], false, 0.5f).Seam(0.75f, [new(0, 0), new(0, 1)], false, 0.5f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            Vector2 place = new(side * 0.115f, 0.43f);
            skirt.Area(dress.Lit(0.1f), anchor, [place + new Vector2(-0.052f, -0.115f), place + new Vector2(0.052f, -0.115f), place + new Vector2(0.049f, 0.09f), place + new Vector2(0.034f, 0.115f), place + new Vector2(-0.034f, 0.115f), place + new Vector2(-0.049f, 0.09f)]).Pocket(anchor, place, new Vector2(0.104f, 0.23f));
            skirt.Line(seam, anchor, 0.014f, [place + new Vector2(-0.053f, -0.1f), place + new Vector2(0.053f, -0.1f)], false).Stitches(thread, anchor, 0, [place + new Vector2(-0.044f, -0.066f), place + new Vector2(0.044f, -0.066f)], false).Stud(button, anchor, place + new Vector2(0, -0.1f), 0.006f);
        }

        tailor.Band(dress.Lit(-0.12f), waist, 0.04f, 0.008f).Trim(seam, 0.005f, Edges.Start | Edges.End);

        // The collar lies over the straps, and the ribbon is tied where its round ends meet.
        tailor.Spread(blouse.Lit(0.05f), blouse.Lit(-0.4f), new Profile((0, 0.02f), (0.1f, 0.012f), (0.25f, -0.002f), (0.5f, -0.006f)), new Profile((0, 0.028f), (0.015f, 0.052f), (0.045f, 0.066f), (0.1f, 0.062f), (0.17f, 0.045f), (0.25f, 0.034f), (0.36f, 0.042f), (0.5f, 0.046f)), 0.004f, 0.012f, 0.012f, (ribbon, 0.007f, 0.0105f));
        float knot = body.Collar - 0.03f;
        Vector3 tied = tailor.Trunk.At(knot, 0, tailor.Worn(knot, 0) + 0.02f);
        tailor.Sling(ribbon, [(0.006f, knot), (0.024f, knot - 0.035f), (0.036f, knot - 0.075f)], 0.019f, 0.012f);
        tailor.Sling(ribbon, [(-0.006f, knot), (-0.02f, knot - 0.03f), (-0.028f, knot - 0.06f)], 0.019f, 0.012f);
        fit.Bow(ribbon, tailor.Trunk.Bind(knot, 0), tied, 0.092f, new Vector3(0, 0.35f, 1));

        tailor.Hose(boots, 0.815f, 1, 0.014f, 0.008f).Trim(boots.Lit(-0.4f), 0.012f, Edges.Start).Laces(blouse, fit.Brass, 0, new Vector2(0.017f, 0.85f), new Vector2(0.02f, 0.99f), 3, 0.0055f).Seam(0.5f, [new(0, 0.82f), new(0, 1)], false, 0.6f);
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber.Lit(-0.4f), 0.165f, 1.06f, 0.044f, 0.014f);
        Toe(upper, boots.Lit(-0.3f), 0.13f);
        upper.Laces(blouse, fit.Brass, 0, new Vector2(0.018f, 0.52f), new Vector2(0.022f, 0.95f), 4, 0.0055f);
        Tread(sole);
    }

    // A loose top with the wide collar of a sailor, a neckerchief under it, a pleated skirt and canvas shoes.
    private void Breeze(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint top = fit.Part(0);
        Paint skirt = fit.Part(1);
        Paint hose = fit.Part(2);
        Paint kerchief = fit.Part(3);
        Paint shoes = fit.Part(4);
        Paint shade = top.Lit(-0.25f);
        float point = body.Bust + 0.035f;
        float depth = body.Collar - point;

        tailor.Trousers(hose, 0.4f, new Profile((-0.1f, 0.006f), (0.4f, 0.006f)));
        tailor.Hose(hose, 0.34f, 1, 0.007f).Seam(0.5f, [new(0, 0.34f), new(0, 1)], false, 0.4f);
        tailor.Top(top, body.Belt - 0.02f, 0.003f, top: body.Belt + 0.1f);
        Sheet pleats = tailor.Skirt(skirt, skirt.Lit(-0.5f), body.Belt + 0.02f, 0.605f, 0.095f, null, 18, 0.008f, isLifted: true);
        pleats.Band(top, 0.84f, 0.875f).Band(top, 0.895f, 0.908f).Trim(skirt.Lit(-0.3f), 0.007f, Edges.End);

        // The top hangs over the skirt; what shows between the ends of the collar is a striped shirt.
        float hem = body.Belt - 0.045f;
        Sheet sheet = tailor.Top(top, hem, 0.014f, 0.034f, 0.007f);
        Vector2[] inset = [new(-0.07f, body.Collar + 0.03f), new(0.07f, body.Collar + 0.03f), new(0.055f, body.Collar - 0.04f), new(0, point - 0.01f), new(-0.055f, body.Collar - 0.04f)];
        sheet.Area(shade.Lit(0.12f), 0, inset);

        foreach (float height in new[] { 0.05f, 0.068f, 0.086f })
        {
            float half = 0.058f * (1 - (height / (depth + 0.02f)));
            sheet.Line(skirt, 0, 0.006f, [new(-half, body.Collar - height), new(half, body.Collar - height)], false);
        }

        tailor.Neckline(sheet, 0.02f, 0.05f, 2, skirt, 0.007f);
        sheet.Band(skirt, hem + 0.022f, hem + 0.03f).Trim(shade, 0.012f, Edges.Start).Seam(0.5f, [new(0, body.Bust), new(0, hem)], false, 0.5f);
        sheet.Pocket(0, new Vector2(-0.085f, body.Waist + 0.0f), new Vector2(0.062f, -0.066f)).Line(skirt, 0, 0.006f, [new(-0.116f, body.Waist + 0.024f), new(-0.054f, body.Waist + 0.024f)], false);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Seam(anchor, [new(side * 0.2f, body.Bust), new(side * 0.17f, body.Waist), new(side * 0.21f, hem)], true, 0.45f);
            sheet.Crease(anchor, new Vector2(side * 0.07f, body.Bust - 0.05f), new Vector2(side * 0.1f, hem + 0.03f), 0.014f, side * 0.34f, 0.008f).Crease(0.5f, new Vector2(side * 0.05f, body.Bust - 0.03f), new Vector2(side * 0.08f, hem + 0.03f), 0.014f, side * 0.34f, 0.008f);
        }

        Sheet sleeve = tailor.Sleeves(top, 0.43f, 0.013f, 0.014f, shade, 0.008f);
        sleeve.Ring(0.05f, 0.5f).Rumple(0, new Vector2(0, 0.26f), new Vector2(0.04f, 0.07f), 3, 0.08f, 0.3f, 0.35f);
        tailor.Cuffs(skirt, 0.375f, 0.45f, 0.03f).Band(top, 0.398f, 0.408f).Band(top, 0.418f, 0.424f);

        // The collar is a square behind and runs to a point in front, where the kerchief is knotted.
        tailor.Spread(
            skirt,
            skirt.Lit(-0.5f),
            new Profile((0, depth), (0.05f, depth * 0.66f), (0.1f, depth * 0.36f), (0.16f, 0.008f), (0.25f, -0.002f), (0.5f, -0.006f)),
            new Profile((0, depth + 0.022f), (0.04f, depth + 0.012f), (0.1f, 0.108f), (0.17f, 0.07f), (0.25f, 0.052f), (0.3f, 0.058f), (0.325f, 0.08f), (0.345f, 0.148f), (0.37f, 0.163f), (0.5f, 0.166f)),
            0.006f,
            0.007f,
            0.026f,
            (top, 0.009f, 0.0135f),
            (top, 0.0175f, 0.0205f));

        float off = tailor.Worn(point - 0.05f) + 0.017f;

        foreach ((int side, float length) in new[] { (1, 0.15f), (-1, 0.125f) })
        {
            // Each end is narrow at the knot, widest near its lower edge and cut to a point.
            float low = point - length;
            float Middle(float height)
                => side * Mathf.Lerp(0.036f, 0.007f, Mathf.InverseLerp(low, point, height));
            float Half(float height)
            {
                float share = Mathf.InverseLerp(low, point, height);
                return share < 0.32f ? Mathf.Lerp(0.004f, 0.029f, share / 0.32f) : Mathf.Lerp(0.029f, 0.009f, (share - 0.32f) / 0.68f);
            }

            Sheet end = fit.Sculpt.Wrap(new Shell(tailor.Trunk, low, point + 0.006f, 14, 6, kerchief)
            {
                Span = height => (Middle(height) - Half(height), Middle(height) + Half(height)),
                Ease = (height, turn) => off + (side > 0 ? 0.003f : 0) + (0.003f * MathF.Cos((turn - Middle(height)) / Half(height) * MathF.PI)),
                Thickness = 0.005f
            });
            end.Trim(kerchief.Lit(-0.28f), 0.004f, Edges.Sides).Shadow(point, point - 0.045f, 0.6f);
            end.Crease(0, new Vector2(side * 0.004f, point), new Vector2(side * 0.024f, low + 0.02f), 0.009f, side * 0.45f, 0.003f);
        }

        tailor.Plate(kerchief.Lit(-0.08f), point + 0.002f, new Vector2(0.032f, 0.03f), 0.026f).Crease(0, new Vector2(-0.006f, 0), new Vector2(-0.003f, 1), 0.007f, 0.5f);

        // Short socks are folded down over the stockings.
        tailor.Cuffs(top, 0.865f, 0.94f, 0.02f, true).Ribs(0.87f, 0.935f, 0.009f, 0.18f).Band(skirt, 0.885f, 0.895f);
        (Sheet upper, Sheet sole) = tailor.Shoes(shoes, fit.Piping, 0.15f, 1.06f, 0.042f, 0.016f);
        Toe(upper, fit.Piping, 0.15f);
        upper.Laces(top, fit.Steel, 0, new Vector2(0.02f, 0.5f), new Vector2(0.024f, 0.93f), 4, 0.0065f).Trim(shoes.Lit(-0.3f), 0.006f, Edges.End);
        sole.Band(kerchief, 0.6f, 0.78f);
        Tread(sole);
    }

    // What is worn for a long day outside: a cropped jacket with its sleeves turned up, a belted tunic that swings around the thighs, leggings and boots with folded tops.
    private void Rambler(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        Paint jacket = fit.Part(0);
        Paint tunic = fit.Part(1);
        Paint cloth = fit.Part(2);
        Paint trim = fit.Part(3);
        Paint boots = fit.Part(4) with { Gloss = 0.1f };
        Paint lining = trim.Lit(-0.12f);
        Paint edge = jacket.Lit(-0.35f);
        Paint dark = boots.Lit(-0.35f);

        tailor.Trousers(cloth, 0.72f, new Profile((-0.1f, 0.006f), (0.15f, 0.008f), (0.45f, 0.008f), (0.72f, 0.006f))).Seam(0.25f, [new(0, -0.05f), new(0, 0.7f)], false, 0.5f);

        Sheet shirt = tailor.Top(tunic, body.Belt - 0.02f, 0.009f);
        tailor.Neckline(shirt, 0.055f, 0.056f, 1.5f, trim, 0.01f);
        shirt.Seam(0, [new(0, body.Collar - 0.07f), new(0, body.Bust - 0.03f)], false, 0.9f).Laces(fit.Hide, fit.Brass, 0, new Vector2(0.014f, body.Bust - 0.012f), new Vector2(0.018f, body.Bust + 0.072f), 3, 0.005f);
        shirt.Crease(0, new Vector2(-0.05f, body.Bust - 0.07f), new Vector2(-0.03f, body.Belt), 0.013f, 0.4f, 0.006f).Crease(0, new Vector2(0.055f, body.Bust - 0.08f), new Vector2(0.03f, body.Belt), 0.013f, -0.4f, 0.006f);

        // Below the belt the tunic swings out, longer behind than in front.
        Sheet hem = tailor.Skirt(tunic, tunic.Lit(-0.45f), body.Belt + 0.012f, 0.785f, 0.078f, ease: 0.004f, fall: turn => 0.035f * (0.5f - (0.5f * MathF.Cos(turn * MathF.Tau))), isLifted: true);
        Gathered(hem, 0.6f, 24).Trim(trim, 0.017f, Edges.End).Ring(0.8f, 0.4f).Stitches(trim, 0, 0, [new(-0.7f, 0.86f), new(0.7f, 0.86f)], false);

        tailor.Belt(fit.Hide, fit.Brass, body.Belt + 0.006f, 0.042f, 0.009f, 0.012f, 0.03f);

        Sheet coat = tailor.Jacket(jacket, lining, body.Waist + 0.02f, 0.13f, 0.15f, 0.018f, 0.018f);
        coat.Ring(body.Bust + 0.06f).Seam(0.5f, [new(0, body.Bust + 0.06f), new(0, body.Waist + 0.04f)], false, 0.6f).Trim(edge, 0.013f, Edges.Start | Edges.Sides).Ring(body.Waist + 0.052f, 0.5f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            coat.Pocket(anchor, new Vector2(side * 0.128f, body.Bust + 0.005f), new Vector2(0.056f, -0.066f), jacket.Lit(0.16f)).Stud(fit.Brass, anchor, new Vector2(side * 0.128f, body.Bust + 0.022f), 0.0055f);
            coat.Seam(0.5f, [new(side * 0.06f, body.Bust + 0.06f), new(side * 0.045f, body.Waist + 0.03f)], true, 0.5f).Stitches(trim, anchor, 0, [new(side * 0.094f, body.Waist + 0.036f), new(side * 0.3f, body.Waist + 0.036f)], false);
        }

        Sheet sleeve = tailor.Sleeves(jacket, 0.52f, 0.014f, 0.014f, lining);
        sleeve.Ring(0.05f).Seam(0.5f, [new(0, 0.06f), new(0, 0.52f)], false, 0.5f);
        tailor.Cuffs(lining, 0.43f, 0.55f, 0.031f).Trim(edge, 0.006f, Edges.Start | Edges.End).Crease(0, new Vector2(-0.05f, 0.47f), new Vector2(0.05f, 0.5f), 0.009f, 0.4f).Crease(0.5f, new Vector2(-0.05f, 0.51f), new Vector2(0.05f, 0.48f), 0.009f, 0.4f);

        // The strap runs from a pouch at the left hip over the right shoulder and back, beneath the collar.
        float hip = body.Belt - 0.02f;
        float shoulder = body.Collar - 0.03f;
        Sheet strap = tailor.Sling(fit.Hide, [.. Enumerable.Range(0, 17).Select(step => 0.23f - (step / 16f)).Select(turn => (turn, Mathf.Lerp(hip, shoulder, MathF.Pow(0.5f - (0.5f * MathF.Sin(turn * MathF.Tau)), 1.15f))))], 0.025f, 0.007f, true);
        strap.Trim(fit.Hide.Lit(-0.4f), 0.004f, Edges.Sides).Line(fit.Brass, 0.5f, 0.02f, [new(-0.0125f, 0.17f), new(0.0125f, 0.17f)], false).Line(fit.Hide.Lit(-0.3f), 0.5f, 0.01f, [new(-0.008f, 0.17f), new(0.008f, 0.17f)], false);
        tailor.Spread(jacket.Lit(0.08f), lining, new Profile((0, 0.075f), (0.09f, 0.06f), (0.14f, 0.028f), (0.2f, 0.002f), (0.5f, -0.008f)), new Profile((0, 0.1f), (0.09f, 0.115f), (0.14f, 0.088f), (0.2f, 0.056f), (0.27f, 0.044f), (0.38f, 0.052f), (0.5f, 0.056f)), 0.15f, 0.01f, 0.016f, (edge, 0, 0.006f), (trim, 0.012f, 0.0145f));
        Pouch(tailor, fit.Hide, 0.21f, body.Belt - 0.06f, new Vector2(0.105f, 0.115f));
        tailor.Gloves(fit.Hide, 0.93f, null, null, 0.006f, 0.002f).Trim(fit.Hide.Lit(-0.4f), 0.005f, Edges.Start).Band(trim, 0.955f, 0.97f);

        tailor.Hose(boots, 0.6f, 1, 0.014f, 0.006f).Seam(0.25f, [new(0, 0.62f), new(0, 1)], false, 0.6f).Band(dark, 0.8f, 0.835f).Buckle(fit.Brass, 0.14f, new Vector2(0, 0.8175f), new Vector2(0.026f, 0.026f)).Rumple(0, new Vector2(0, 0.92f), new Vector2(0.05f, 0.05f), 3, 0.09f, 0.1f, 0.45f);
        tailor.Cuffs(boots.Lit(0.2f), 0.57f, 0.69f, 0.024f, true, 0.01f).Trim(trim, 0.009f, Edges.End).Trim(dark, 0.006f, Edges.Start).Seam(0.25f, [new(0, 0.57f), new(0, 0.69f)], false, 0.6f);
        (Sheet upper, Sheet sole) = tailor.Shoes(boots, fit.Rubber.Lit(-0.4f), 0.165f, 1.12f, 0.046f);
        Toe(upper, dark, 0.14f);
        upper.Band(dark, 0.6f, 0.72f).Buckle(fit.Brass, 0.14f, new Vector2(0, 0.66f), new Vector2(0.026f, 0.024f));
        Tread(sole);
    }

    // Folds side by side around a skirt that are deepest at its band.
    private Sheet Gathered(Sheet skirt, float end, int folds)
        => skirt.Light((_, along, turn) =>
        {
            float place = (turn * folds) + (0.3f * MathF.Sin(turn * MathF.Tau * 3)) + (0.2f * MathF.Sin(turn * MathF.Tau * 7));
            float reach = 1 - (along / (end * (1 + (0.35f * MathF.Sin(turn * MathF.Tau * 11)))));
            return 0.4f * MathF.Sqrt(Math.Clamp(reach, 0, 1)) * MathF.Cos(place * MathF.Tau);
        });

    // A round button that stands out from the cloth.
    private void Button(Tailor tailor, Paint paint, float height, float turn, float ease, float radius)
    {
        Bind bind = tailor.Trunk.Bind(height, turn);
        Vector3 middle = tailor.Trunk.At(height, turn, tailor.Worn(height, turn) + ease);
        tailor.Fit.Sculpt.Ball(paint, bind, middle, new Vector3(radius, radius, radius * 0.5f));
        tailor.Fit.Sculpt.Ball(paint.Lit(-0.3f), bind, middle + (Vector3.Back * radius * 0.28f), new Vector3(radius * 0.5f, radius * 0.5f, radius * 0.3f));
    }

    // A shirt with a small collar whose sleeves are rolled up above the elbows.
    private void Shirt(Tailor tailor, Paint shirt)
    {
        BodyMeasures body = tailor.Measures;
        Sheet sheet = tailor.Top(shirt, body.Belt - 0.02f, 0.007f);
        tailor.Neckline(sheet, 0.05f, 0.05f, 1.2f, shirt.Lit(-0.3f), 0.008f);
        sheet.Seam(0, [new(0.011f, body.Collar - 0.05f), new(0.011f, body.Belt)], false, 0.5f).Seam(0, [new(-0.011f, body.Collar - 0.05f), new(-0.011f, body.Belt)], false, 0.3f);

        for (int button = 0; button < 3; button++)
        {
            sheet.Stud(shirt.Lit(-0.45f), 0, new Vector2(0, body.Collar - 0.075f - (button * 0.06f)), 0.0048f);
        }

        Sheet sleeve = tailor.Sleeves(shirt, 0.45f, 0.017f, 0.01f, shirt.Lit(-0.35f), 0.006f);
        sleeve.Ring(0.05f, 0.5f).Rumple(0, new Vector2(0, 0.3f), new Vector2(0.04f, 0.08f), 4, 0.09f, 0.4f, 0.4f);
        tailor.Cuffs(shirt.Lit(0.06f), 0.375f, 0.475f, 0.028f).Crease(0, new Vector2(-0.05f, 0.4f), new Vector2(0.05f, 0.43f), 0.009f, 0.4f).Crease(0.5f, new Vector2(-0.05f, 0.44f), new Vector2(0.05f, 0.41f), 0.009f, 0.4f);
        tailor.Collar(shirt, shirt.Lit(-0.3f), 0.034f, 0.02f, 0.07f, 0.004f, 0.01f).Trim(shirt.Lit(-0.25f), 0.004f, Edges.End);
    }

    // A buttoned waistcoat of wool with two small pockets, drawn in behind with a strap.
    private void Waistcoat(Tailor tailor, Paint vest, Paint lining)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        float low = body.Belt - 0.045f;
        Sheet sheet = tailor.Jacket(vest, lining, low, 0.012f, 0.18f, 0.016f, 0.012f);
        sheet.Trim(vest.Lit(-0.32f), 0.01f, Edges.Start | Edges.Sides).Seam(0.5f, [new(0, body.Collar), new(0, low)], false, 0.5f);

        for (int button = 0; button < 4; button++)
        {
            sheet.Stud(fit.Hide.Lit(-0.35f), 0, new Vector2(0.026f, body.Bust - 0.09f - (button * 0.052f)), 0.0068f);
        }

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            sheet.Seam(anchor, [new(side * 0.12f, body.Bust + 0.04f), new(side * 0.095f, body.Waist), new(side * 0.11f, low)], true, 0.55f);
            sheet.Line(vest.Lit(-0.3f), anchor, 0.013f, [new(side * 0.07f, body.Belt + 0.022f), new(side * 0.132f, body.Belt + 0.03f)], false).Seam(anchor, [new(side * 0.07f, body.Belt + 0.03f), new(side * 0.132f, body.Belt + 0.038f)], false, 0.7f);
        }

        // Somebody has mended the shoulder blade.
        sheet.Area(vest.Lit(0.25f), 0.5f, [new(0.045f, body.Bust + 0.045f), new(0.098f, body.Bust + 0.038f), new(0.094f, body.Bust - 0.022f), new(0.042f, body.Bust - 0.014f)]).Stitches(lining, 0.5f, 0, [new(0.05f, body.Bust + 0.04f), new(0.093f, body.Bust + 0.033f), new(0.089f, body.Bust - 0.017f), new(0.047f, body.Bust - 0.009f), new(0.05f, body.Bust + 0.04f)], false);
        sheet.Line(vest.Lit(-0.35f), 0.5f, 0.018f, [new(-0.09f, body.Waist - 0.02f), new(0.09f, body.Waist - 0.02f)], false).Buckle(fit.Steel, 0.5f, new Vector2(0.012f, body.Waist - 0.02f), new Vector2(0.026f, 0.024f));
        tailor.Sleeves(vest, 0.045f, 0.03f, 0.008f, lining).Trim(vest.Lit(-0.32f), 0.009f, Edges.End);
    }

    // Loose trousers with their ends turned up, and a patch on the left knee when there is a paint for one.
    private void Slacks(Tailor tailor, Paint cloth, Paint? patch)
    {
        Fitting fit = tailor.Fit;
        Profile cut = new((-0.1f, 0.006f), (0.05f, 0.014f), (0.25f, 0.026f), (0.5f, 0.036f), (0.72f, 0.042f), (0.88f, 0.046f), (1, 0.046f));
        Sheet legs = tailor.Trousers(cloth, 0.88f, cut);
        legs.Seam(0.25f, [new(0, -0.08f), new(0, 0.88f)], false, 0.5f).Seam(0.09f, [new(-0.03f, -0.07f), new(0.004f, 0.02f), new(0.05f, 0.05f)], true, 0.6f);
        tailor.Cuffs(cloth.Lit(0.22f), 0.79f, 0.89f, 0.053f, true).Seam(0.25f, [new(0, 0.79f), new(0, 0.89f)], false, 0.5f);

        if (patch is { } mended)
        {
            float knee = fit.Body.Knee;
            Sheet sheet = tailor.Patch(fit.Body.Leg(1), mended, (knee - 0.085f, knee + 0.085f), 0.02f, 0.125f, cut[knee] + 0.004f, 0.006f);
            sheet.Stitches(mended.Lit(-0.6f), 0.02f, 0, [new(-0.045f, knee - 0.068f), new(0.045f, knee - 0.068f), new(0.045f, knee + 0.066f), new(-0.045f, knee + 0.066f), new(-0.045f, knee - 0.068f)], false);
        }
    }

    // Laced boots that have been resoled more than once, with a knitted sock above them.
    private void Workboots(Tailor tailor, Paint boots, Paint laces)
    {
        Fitting fit = tailor.Fit;
        Paint leather = boots with { Gloss = 0.08f };
        tailor.Hose(fit.Piping.Lit(-0.12f), 0.8f, 1, 0.008f).Ribs(0.8f, 1, 0.01f, 0.2f);
        tailor.Hose(leather, 0.885f, 1, 0.02f, 0.008f).Trim(leather.Lit(-0.4f), 0.01f, Edges.Start);
        (Sheet upper, Sheet sole) = tailor.Shoes(leather, fit.Hide.Lit(-0.45f), 0.175f, 1.12f, 0.04f, 0.016f);
        Toe(upper, leather.Lit(-0.28f), 0.15f);
        upper.Laces(laces, fit.Brass, 0, new Vector2(0.02f, 0.5f), new Vector2(0.024f, 0.96f), 5, 0.006f).Dab(-0.2f, 0.1f, new Vector2(0.02f, 0.3f), new Vector2(0.03f, 0.14f));
        Tread(sole);
    }

    // A bag as wide as two hands with a flap and two straps, at the left hip.
    private void Satchel(Tailor tailor, Paint leather, Paint metal)
    {
        float height = tailor.Measures.Belt - 0.15f;
        float turn = 0.27f;
        float off = tailor.Worn(height) + 0.062f;
        Vector2 size = new(0.2f, 0.16f);
        float half = size.X * 0.5f / tailor.Girth(height, off);
        Sheet bag = tailor.Patch(tailor.Trunk, leather, (height - (size.Y * 0.5f), height + (size.Y * 0.5f)), turn, half, off, 0.055f);
        float lid = height - (size.Y * 0.12f);
        bag.Light((_, along, _) => along > lid ? 0.14f : -0.08f).Shadow(lid, lid - 0.03f, 0.9f).Ring(lid, 0.9f).Trim(leather.Lit(-0.42f), 0.008f, Edges.Start | Edges.End | Edges.Sides, 0.9f);

        foreach (float across in new[] { -0.048f, 0.048f })
        {
            bag.Line(leather.Lit(-0.42f), turn, 0.018f, [new(across, height + (size.Y * 0.42f)), new(across, height - (size.Y * 0.3f))], false).Buckle(metal, turn, new Vector2(across, lid - 0.012f), new Vector2(0.026f, 0.024f));
        }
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
