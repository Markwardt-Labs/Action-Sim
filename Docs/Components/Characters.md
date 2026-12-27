# Characters

A hero is built in code from what its player chose. `Appearance` is the choice and `Wardrobe` what there is to choose from. `CharacterForge` builds the body: `Physique` gives it its shape from the measures in `MeasureBook`; `Anatomy`, `Tailor` and `Hairdresser` lay skin, clothes and hair over it with the tools in `Source/Presentation/Sculpting/`; `FacePainter` paints the face; and `Shaders/Character.gdshader` shows it. The monsters and all weapons are made with the same tools, so that everyone belongs to one world.

## A look is fifteen numbers

An `Appearance` holds one byte for each `LookPart`: body, face, eyes, skin, hair, hair color, three colors for what is worn on the head, outfit, and five colors for its parts. It is written as hexadecimal text with the journey and for `--look`, and sent as its bytes when a player joins and while they make their hero. The host hands it on in the roster without reading it, since the simulation has no use for it.

`Wardrobe` holds the lists the numbers point into and makes the choices. Every list goes around, so any number means something and nothing a stranger sends can ask for what is not there. Another outfit, or another way to wear the hair, comes in the colors it has by itself, because its parts are other parts. Hats and helmets are ways to wear the hair rather than a choice of their own: each comes with hair of its own, cut to go with it and to fit under it. What only the story hands out, such as the clothes of the townsfolk, is in the same lists without being offered. Every outfit and every way to wear the hair names the body it is made for (`Fashion`), although each is cut to fit both, and six outfits are basic. Headwear that is more than simple names the outfit it comes with, and is only offered to who has that. `Outfitter` goes by all of this when it says what a new hero may wear: the basic outfits, any hair and simple headwear, and nothing made for the other body unless the player wants them mixed. The people of the story are made of these lists as well (`FolkBook`), each with a body, a face and clothes of their own.

Since a number is a place in a list, the lists are part of the protocol. Taking an entry out or changing their order would make two builds show the same hero differently, so it bumps the version; a new entry goes at the end.

## The manner

Heroes are drawn the way the action RPGs of the consoles drew theirs in the 2000s: slender bodies about seven heads tall and long in the leg, with a large head, large hands and shoes with thick soles; a face of large eyes above a small nose and mouth, which narrows to a small chin; hair in a few broad locks or sharp tufts rather than in strands; and clothes in which every fold, seam, zip and shine is painted. A man's body runs straight down from square shoulders, a woman's is drawn in at the waist above wide hips. These are the proportions of a genre, learned by measuring characters of it and set down by hand in `MeasureBook`. The faces, the hair, the outfits and the weapons are designs of this game.

## One surface on the shared skeleton

A body is a single mesh of thirty to sixty thousand triangles that bends with the bones. `Physique` turns its measures into limbs: the trunk, the neck, the arms, the legs and the head, which run into each other so that nothing opens where they bend. A body also says where its joints are, which the puppet that wears it takes over. Only the thighs and the shins are as long as those of the skeleton, whatever the build, because the feet of the animations would leave the ground otherwise.

`Sculpt` gathers the surface, and its one tool is the shell: rows of faces wrapped around a `Limb`, which is anything that can say where its surface is along and around it and which bones that place follows. A part of the body is a limb, and so are a lock of hair and a tail of cloth. A shell can stop short of going all the way around, can have a thickness, which gives cloth an inner wall and closed edges, and is turned the right way out by itself, so that whoever describes a shape need not care which way it winds.

A garment takes the place of the body it covers instead of lying on top of it, so nothing can poke through. `Tailor` keeps track of what is covered and builds as skin whatever is left bare at the end. It also tells how far what stands around the neck reaches, and `Hairdresser` lets a lock fall outside of a collar or a hood, or tucks it in, since hair that passes through cloth is the first thing one notices. Hair lies on the head in layers: the scalp, a mat of low locks that fills what would be bare between the tufts of a spiky style, and over it the locks that make its shape, which stay close to the skull above its widest place and hang or turn in to the neck below. What is worn on the head presses it down first (`Press`), under all of a hat or only along a band, so that a strap or a cloth lies on the hair instead of in it or above it.

Whatever hangs loose is bound to a `SpringChain`: a few bones of its own after those of the skeleton, which the puppet swings. A ribbon or a braid is one chain. A skirt, the tails of a coat, a cape and a wide sleeve are strips side by side (`Sculpt.Drape`), sewn to each other, with every corner of the cloth between two of them. A chain names the parts of the body it stays out of (the `Bulk`s of the `Physique`), and the strips of a skirt the thighs that lift them. Plates of armor stay firm. Combed hair that falls below the jaw hangs as one curtain (`Hairdresser.Loosen`), so that its layers stay together, long locks swing by themselves, and the points of short ones give a little, while the scalp and whatever is worn on the head stay where they are.

The edge of the hair is painted on the scalp rather than built: a soft tint between skin and hair, and over it two rows of small slanted points, so that short hair fades in instead of ending in a line.

An outfit or a way to wear the hair is then a method in `OutfitBook` or `HairBook` that cuts, sews and paints with these, and a new one needs nothing else.

## Painted, not lit

Every shell is a `Sheet` laid out flat, on which whoever wrapped it goes on painting, in meters on the cloth itself: colors first, then what is sewn or printed on, and light and shade with everything, a crease as much as the hollow of an elbow. The sheets of a body are packed onto one `Canvas` in the largest scale at which all of them fit, so a body has one picture and one material however many colors it wears, and no part is painted more coarsely than another by accident.

Two rules make the manner of the pictures. A round thing is light in the middle and darker toward its sides, wherever the sun stands, and shade deepens and saturates a color instead of graying it. The shader follows both (`Painted.gdshaderinc` holds them for every surface of the game): it has no ambient light and no outline, and the sun only leans on what is painted, by about a third and with a soft edge, so a hero keeps its volume in the shade and does not turn to plastic in the light. Heads show no shadows from outside, or the hair would throw a blotch across the forehead, and are lit much like the smooth skull underneath, or the nose would wear a patch of shade by itself.

The alpha of the picture tells how far each place takes on the color of a form: all of the way for the accent of the outfit, a little for the rest of it, not at all for skin and hair. A form therefore needs no picture of its own.

## The face is a second picture

`FacePainter` paints a face from the measures of a `FaceStyle`: eyes under a heavy line of lashes, dark on top and lighter at the bottom with a light in them, thin brows, a nose told by the light on its tip and the shade under it, shaded lips, rosy cheeks. A man's eyes are painted narrower and his brows lower and heavier than the same face on a woman. It paints nothing where there is no feature, so the skin of the head shows through, and the picture is laid straight onto the front of the head, the way a face is drawn. A picture with the eyes shut takes its place for a blink, and stays while the hero is hurt or down.

## Built beside the game

A body takes some tenths of a second to build and paint, which no frame has to spare. An `Order` therefore makes it on worker threads (`Workshop`, which leaves half of the processor to the game and takes what somebody waits for before what is made ahead), and what it makes is plain numbers: a mesh or a texture is handed to the engine only when somebody shows it. Nothing that builds may touch the engine.

`PlayerView` dresses a hero once its look is ready and shows the last one until then, or nothing before the first. Looks are built one after the other, so of the many a player leafs through only the one that was begun and the one they stop at are built. `CharacterForge` keeps the two dozen asked for last, so players who look alike share a body and a town full of people does not push its own bodies out. It builds one mesh for each way the hands can be closed around blades, all on the same picture.

## Why in code

Models from a modeling program were rejected. Nothing has to be bought or borrowed; two bodies and every face, way to wear the hair and outfit fit together without one combination made by hand; every part takes any color; and a test can read a body back. The price is that a shape is only as fine as someone was willing to describe it.

## Checked, not watched

`CharacterTests` builds every outfit and every way to wear the hair on both bodies and measures what comes of it: enough triangles, no holes one could look into the body through (`MeshProbe`), nothing left unpainted (`PaintProbe`), hair that lies close to the head and keeps out of collars and hoods, hats that cover it, and hands that close around a hilt. It dyes every part of every outfit, hat and helmet and counts what changed, so a part a player can give a color to is never one that shows nothing. `SculptTests` holds the tools to what they promise, and `LookTests` feeds the wardrobe numbers no list is long enough for.
