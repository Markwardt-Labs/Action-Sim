namespace Markwardt.LingeringSky;

/// <summary>Everything that is said in the story, word for word.</summary>
internal sealed class TalkBook
{
    private readonly Dictionary<TalkId, TalkDefinition> talks = new();

    /// <summary>Writes the book.</summary>
    public TalkBook()
    {
        FirstDay();
        SecondDay();
        ThirdDay();
        Hollow();
        Leaving();
        ByDay();
        AtTheFair();
        GrownFaint();
        Oddities();
        PassingBy();
        AtTheirDoors();
        OutForTheFair();
    }

    /// <summary>Every talk.</summary>
    public IReadOnlyDictionary<TalkId, TalkDefinition> All => talks;

    /// <summary>Finds a talk.</summary>
    /// <param name="id">Which one.</param>
    /// <returns>The talk, or null when there is none of that number.</returns>
    public TalkDefinition? Find(TalkId id)
        => talks.GetValueOrDefault(id);

    private void FirstDay()
    {
        Add(TalkId.DotMorning,
            Say(Townsfolk.Dot, "There you are. Mind your fingers, they're hot. They're always hot."),
            Say(Townsfolk.Dot, "One for Nell at the post, one for Merrin at the wash house, one for Osk down on the quay."),
            Say(Townsfolk.Dot, "And the heel for Orrin, up at the mill. Orrin likes the heel."),
            Say(Townsfolk.Dot, "Off you go, while it's warm. The town won't wake up by itself."));
        Ask(TalkId.NellBread,
            [
                new("Any post for us?", Say(Townsfolk.Nell, "Not today. There's one for a number seven, but there isn't a number seven.")),
                new("Who writes them all?", Say(Townsfolk.Nell, "Do you know, I've never looked. That would be rude."))
            ],
            Say(Townsfolk.Nell, "Is it that time already? Put it on the ledger. No, the other ledger."),
            Say(Townsfolk.Nell, "Smells the way it did yesterday. That's the best thing about bread."));
        Add(TalkId.MerrinBread,
            Say(Townsfolk.Merrin, "Ah, breakfast. Hang on, my hands are all suds."),
            Say(Townsfolk.Merrin, "I've washed this one sheet since I came in. It was clean when I started. It's very clean now."));
        Add(TalkId.OskBread,
            Say(Townsfolk.Osk, "Good. A net's no good to anybody on an empty stomach."),
            Say(Townsfolk.Osk, "See that hole? I mend it, and there it is again on the other side. Holes move, you know."));
        Ask(TalkId.OrrinBread,
            [
                new("What does it grind?", Say(Townsfolk.Orrin, "Grind? Oh, it doesn't grind anything. You wouldn't want it to stop, though.")),
                new("There isn't any wind.", Say(Townsfolk.Orrin, "No. There hardly ever is. It's a very good mill."))
            ],
            Say(Townsfolk.Orrin, "The heel! You remembered. Set it down there, my hands are all oil.", FolkGesture.Oil),
            Say(Townsfolk.Orrin, "She squeaks if I leave her a day. So I don't leave her a day.", FolkGesture.Oil),
            Say(Townsfolk.Orrin, "I'll be down to sweep the platform by dusk. The train's due out tomorrow."));
        Add(TalkId.DotDone,
            Say(Townsfolk.Dot, "All of it? And still warm? Then this one's yours. Put it in your bag for later."),
            Say(Townsfolk.Dot, "And take this button, it's come off again. I never can find the coat it belongs to."),
            Say(Townsfolk.Dot, "Maud's chalked up a chore, if you're not in a hurry. You never are."));
        Add(TalkId.MaudParcels,
            Say(Townsfolk.Maud, "Parcels for the chandler. You could walk them out, but then what would I keep punts for?"),
            Say(Townsfolk.Maud, "Take a punt each. Stand at the back, lean on the pole, and let the water do the thinking."),
            Say(Townsfolk.Maud, "Round the outside of the Planks, to the very end. The chandler's always at the very end."));
        Add(TalkId.OarDrop,
            Tell("An oar leans on its post, still wet from this morning."),
            Tell("Under the blade hangs a drop of water. It is not falling."),
            Say(Townsfolk.Posy, "It's only thinking about it."));
        Add(TalkId.ChandlerParcels,
            Say(Townsfolk.Chandler, "Ha! String, paper, more string. Somebody packs these beautifully."),
            Say(Townsfolk.Chandler, "I'll have this open in no time. You wouldn't knock those three cork floats off their posts for me?"),
            Say(Townsfolk.Chandler, "A punt pole reaches. Don't swing it, lean into it. All the way from the heel."));
        Add(TalkId.ChandlerDone,
            Say(Townsfolk.Chandler, "Every one! You've a good straight arm. Here, bread and a bit of jam, and keep one of the corks."),
            Say(Townsfolk.Chandler, "Who'd want to put floats up on a post? I must have had a reason."));
        Add(TalkId.PosyReeds,
            Say(Townsfolk.Posy, "There you are! The reeds have grown over the boards again. In one night!"),
            Say(Townsfolk.Posy, "Or I forgot to cut them. Same thing, really."),
            Say(Townsfolk.Posy, "Here, take a knife. Three quick ones and they lie down. Right along to the gap."));
        Add(TalkId.PosyPegs,
            Say(Townsfolk.Posy, "Look at that, somewhere to put your feet. Now the pegs. They've all come up."),
            Say(Townsfolk.Posy, "Take the mallet and don't hurry. Let it get heavy behind you, and then let go."));
        Add(TalkId.PosyPath,
            Say(Townsfolk.Posy, "There. It'll hold till we need to do it again."),
            Say(Townsfolk.Posy, "It's your turn to wind the box, isn't it? It's nearly dusk."),
            Say(Townsfolk.Posy, "Come out to the hulk after. I found something for the shelf."));
        Ask(TalkId.OrrinDusk,
            [
                new("Where does the train go?", Say(Townsfolk.Orrin, "Out, I should think. That's what they're for.", FolkGesture.Sweep)),
                new("What's that you're whistling?", Say(Townsfolk.Orrin, "Was I? I couldn't tell you. It hasn't got an end.", FolkGesture.Sweep))
            ],
            Say(Townsfolk.Orrin, "Evening. Mind the bit I've swept.", FolkGesture.Sweep),
            Say(Townsfolk.Orrin, "The box is on its shelf in the waiting room. Twelve turns, not thirteen.", FolkGesture.Sweep));
        Add(TalkId.BoxWound,
            Tell("Twelve turns. The lid lifts a little, as if to breathe."),
            Tell("The whole town knows this tune. Nobody has ever asked where it comes from."));
        Add(TalkId.PosyShelf,
            Say(Townsfolk.Posy, "Hear it? It comes all the way out here. You'd think the water would get in the way.", FolkGesture.SitTalk),
            Say(Townsfolk.Posy, "I put the doll on the shelf. I found it standing in the road, as if it had walked there.", FolkGesture.SitTalk),
            Say(Townsfolk.Posy, "Go on, look at it. It won't lie down. I've tried.", FolkGesture.SitTalk));
        Add(TalkId.LookTop,
            Tell("A wooden top, worn smooth. It spins a little too long, and it leans away when you reach for it."));
        Add(TalkId.LookOar,
            Tell("Half the blade of an oar, split down the grain. It must have been held up against something."));
        Add(TalkId.LookDoll,
            Tell("A painted doll with a round, heavy foot. Push it over, and it stands up quicker than it fell."));
        Ask(TalkId.PosyNight,
            [
                new("Because they're nice.", Say(Townsfolk.Posy, "They're not that nice.", FolkGesture.SitTalk)),
                new("I don't know.", Say(Townsfolk.Posy, "No. Me neither.", FolkGesture.SitTalk)),
                new("They looked lonely.", Say(Townsfolk.Posy, "...Yes. That's it, a bit.", FolkGesture.SitTalk))
            ],
            Say(Townsfolk.Posy, "Why do we do that? Bring things home, I mean. Things nobody wants.", FolkGesture.SitTalk));
    }

    private void SecondDay()
    {
        Add(TalkId.HaleLantern,
            Say(Townsfolk.Hale, "Catch it! Oh, catch it! That's the big one for the fair!", FolkGesture.Point),
            Say(Townsfolk.Hale, "Up there, on the roofs. I only turned round to look at the mill. It stopped, just for a breath.", FolkGesture.Point),
            Say(Townsfolk.Hale, "There's crates by the bakery. I'd go myself, but I'm holding this ladder.", FolkGesture.Point));
        Add(TalkId.LanternCaught,
            Say(Townsfolk.Posy, "You did it! I ran the whole way underneath in case you fell. You didn't even fall."),
            Say(Townsfolk.Posy, "It was as if it wanted to be up there. Well. Maud's got the raft out!"));
        Add(TalkId.MaudTipping,
            Say(Townsfolk.Maud, "Rules! There's three. Stay on the raft. Don't cry if you're wet. I'm always right."),
            Say(Townsfolk.Maud, "Posy winds up like a barn door, so you'll see it coming. Block it, or step aside, and then shove."),
            Say(Townsfolk.Maud, "First to three."));
        Add(TalkId.TippingDone,
            Say(Townsfolk.Posy, "All right! All right. You win. There's a fish in my boot."),
            Say(Townsfolk.Maud, "Good clean tipping. If you've still not had enough, the raft's there. I'll count for anybody."));
        Add(TalkId.DotSharing,
            Say(Townsfolk.Dot, "Just look at all this. I've baked for the whole town, and then I think I did it again."),
            Say(Townsfolk.Dot, "Take a tray round before it cools. Anybody who looks hungry. That's everybody."),
            Say(Townsfolk.Dot, "And eat something yourself. You look like a coat on a hook."));
        Add(TalkId.IdaFood,
            Say(Townsfolk.Ida, "Oh, you shouldn't have. Is there a bigger one?", FolkGesture.SitTalk),
            Say(Townsfolk.Wystan, "Every time. Ida says that every time.", FolkGesture.SitTalk),
            Say(Townsfolk.Ida, "I've never said it before in my life.", FolkGesture.SitTalk));
        Add(TalkId.JoryFood,
            Say(Townsfolk.Jory, "For me? Just as I was thinking of lunch. I was also thinking there used to be a door on that house."),
            Say(Townsfolk.Jory, "You'd have to climb in at the window. Imagine! Every day!"));
        Add(TalkId.TaceFood,
            Say(Townsfolk.Tace, "Thank you. I play better with crumbs in the strings."),
            Say(Townsfolk.Tace, "Listen, though. Did that note come back late to you? No? Good. Good."));
        Ask(TalkId.PosyKnock,
            [
                new("It was thunder.", Say(Townsfolk.Posy, "There's no cloud.")),
                new("Somebody at a door.", Say(Townsfolk.Posy, "Whose, though?")),
                new("I didn't hear anything.", Say(Townsfolk.Posy, "You jumped. I saw you jump."))
            ],
            Say(Townsfolk.Posy, "There! You heard it. Tell me you heard it.", FolkGesture.LookUp),
            Say(Townsfolk.Posy, "Up there. Like knuckles on a table, a long way off.", FolkGesture.LookUp));
        Ask(TalkId.PosyReflections,
            [
                new("It's only the ripples.", Say(Townsfolk.Posy, "There aren't any ripples.")),
                new("Do it again.", Say(Townsfolk.Posy, "I don't think I want to."))
            ],
            Say(Townsfolk.Posy, "Lean over. Now move your arm. No, look at the other one. The one in the water."),
            Say(Townsfolk.Posy, "It's late."),
            Say(Townsfolk.Posy, "You did see it. We'll both say so tomorrow, whatever anybody tells us. Promise."));
    }

    private void ThirdDay()
    {
        Add(TalkId.PosyFair,
            Say(Townsfolk.Posy, "Every lamp from the Crook to the water. And nobody's looking up. Not one of them.", FolkGesture.LookUp),
            Say(Townsfolk.Posy, "Those lines weren't there yesterday. It's like frost. On the sky!", FolkGesture.LookUp),
            Say(Townsfolk.Posy, "Somebody has to wind the box. You go, and I'll keep you a place. Come back quick, all right?"));
        Add(TalkId.OrrinForgets,
            Say(Townsfolk.Orrin, "Ah. You'll be wanting the box. The train's due out..."),
            Say(Townsfolk.Orrin, "It's due out..."),
            Say(Townsfolk.Orrin, "Isn't that funny. I had the word this morning. It's the one after today."),
            Say(Townsfolk.Orrin, "Go on, wind it. It'll come back to me."));
        Add(TalkId.FairReturn,
            Say(Townsfolk.Posy, "There, that's better. With the tune going, you can almost not hear..."),
            Say(Townsfolk.Posy, "It's stopped. The mill. It's stopped.", FolkGesture.Point));
        Add(TalkId.SkyBroken,
            Say(Townsfolk.Posy, "That's a boat. That's a boat, in the sky.", FolkGesture.Point),
            Say(Townsfolk.Posy, "It's right over the Halt. They're going for the... what have we even got over there?", FolkGesture.Point),
            Say(Townsfolk.Posy, "What are THOSE?"));
        Add(TalkId.PickTool,
            Say(Townsfolk.Posy, "They're coming down in the square! Get hold of something! There, on the barrels!", FolkGesture.Point),
            Say(Townsfolk.Posy, "The knife, the pole, the mallet, take them all! But only one goes in your hands, so pick!", FolkGesture.Point));
        Add(TalkId.PosyTools,
            Say(Townsfolk.Posy, "The spade went right through it! But that thing of yours hit. Why did it hit?"),
            Say(Townsfolk.Posy, "I don't care why. Don't let go of it. Come on, the lane!"));
        Add(TalkId.Thieves,
            Tell("There is somebody in the waiting room. A mask, and two hands round the box."),
            Tell("Whoever it is has stopped, and is listening."),
            Say(Townsfolk.Vell, "Bring it. Now."),
            Tell("The lid goes down."));
        Add(TalkId.OutsidersMeet,
            Say(Townsfolk.Posy, "That's ours! Put it back!"),
            Say(Townsfolk.Vell, "Stand aside. Nobody here needs to be hurt.", FolkGesture.Stand),
            Say(Townsfolk.Cas, "They've only got sticks.", FolkGesture.Stand),
            Say(Townsfolk.Vell, "Then be gentle, and be quick.", FolkGesture.Stand));
        Add(TalkId.OutsidersLeave,
            Say(Townsfolk.Cas, "Stay down. Please.", FolkGesture.Stand),
            Say(Townsfolk.Vell, "Up. It won't stay open.", FolkGesture.Stand));
        Add(TalkId.PosyTook,
            Say(Townsfolk.Posy, "The lane. Look at the lane. It's bending."),
            Say(Townsfolk.Posy, "It started when they took it."));
    }

    private void Hollow()
    {
        Add(TalkId.WakePlatform,
            Say(Townsfolk.Posy, "You're awake. Good. Don't look at the town yet."),
            Tell("Everybody looks at the town."),
            Say(Townsfolk.Orrin, "Good morning. Mind the bit I've swept.", FolkGesture.Sweep),
            Say(Townsfolk.Posy, "It's quieter here than over there. It's as if it hasn't noticed yet."),
            Say(Townsfolk.Posy, "They went up. So we go up after them, and we get it back. And there's one thing in this whole town that's built to leave it."));
        Add(TalkId.EngineLook,
            Say(Townsfolk.Posy, "I had the cab floor up. Look at this! Glass and metal, all in one piece. Well. It was."),
            Say(Townsfolk.Posy, "It's cracked right through, and the frame's gone too. And here, there's a gap. Something's meant to sit in it."),
            Say(Townsfolk.Orrin, "So big. A round end, and a notch here, and here.", FolkGesture.Hold),
            Say(Townsfolk.Orrin, "I oiled that this morning.", FolkGesture.Hold),
            Say(Townsfolk.Posy, "...You oil the mill in the morning."),
            Say(Townsfolk.Posy, "So. Iron and proper tools from the chandler. Lamp glass, Maud has some in the winter boathouse. And whatever's up in the mill."),
            Say(Townsfolk.Posy, "Three things. That's nearly a chore. Any order you like, and mind the walk, it goes to odd places now."));
        Add(TalkId.PosyFirstBack,
            Say(Townsfolk.Posy, "You got it! And you're in one piece. Let me see. Oh, this is good. This is really good."),
            Say(Townsfolk.Posy, "There's paint in the shed, if you want to do something while I bang things. It ought to look like somebody's."));
        Add(TalkId.PosySecondBack,
            Say(Townsfolk.Posy, "That's two. It hummed at me when I put the glass near it. I hummed back, just to be polite."),
            Say(Townsfolk.Posy, "It ought to have a name. I'm not getting into a thing without a name."));
        Ask(TalkId.PosyHalt,
            [
                new("Are you all right?", Say(Townsfolk.Posy, "I'm fixing something. I'm always all right when I'm fixing something.", FolkGesture.Mend)),
                new("What's missing?", Say(Townsfolk.Posy, "Iron and tools at the end of the Planks, lamp glass out on the mere, and whatever it is in the mill.", FolkGesture.Mend)),
                new("Can it really leave?", Say(Townsfolk.Posy, "It's got a whistle, and seats, and a timetable. What else does a train need?", FolkGesture.Mend))
            ],
            Say(Townsfolk.Posy, "Hold that. No, the other end. What is it?", FolkGesture.Mend));
        Add(TalkId.OrrinWaits,
            Say(Townsfolk.Orrin, "I've told people about this train every day. You'd think I'd have wondered.", FolkGesture.Sweep),
            Say(Townsfolk.Orrin, "Shall I tell you something? My hands know that engine. They won't tell me how.", FolkGesture.Sweep));
        Add(TalkId.ChandlerHolds,
            Say(Townsfolk.Chandler, "Nearly there. String, paper, more string. Is it still morning?"),
            Say(Townsfolk.Chandler, "The shop? It's at the end. It was at the end. Something's sitting in it, and it rattles."));
        Add(TalkId.ChandlerFree,
            Say(Townsfolk.Chandler, "Look! Look at that! It's open!"),
            Say(Townsfolk.Chandler, "It's string. I ordered string."),
            Say(Townsfolk.Chandler, "Take the iron, and take the good tools. And my jam, take it, I can't remember what it's for."));
        Add(TalkId.MaudHolds,
            Say(Townsfolk.Maud, "Somebody's let the water out. No matter. She'll want tarring all the same.", FolkGesture.Tar),
            Say(Townsfolk.Maud, "Lamp glass? In the winter boathouse, past the hulk. Mind the long fellow in there. He lies still, and then he doesn't.", FolkGesture.Tar),
            Say(Townsfolk.Maud, "Don't run from him. Stand till he goes, and then be somewhere else.", FolkGesture.Tar));
        Add(TalkId.MaudFree,
            Say(Townsfolk.Maud, "You've got it, then. Good glass, that.", FolkGesture.Tar),
            Say(Townsfolk.Maud, "I'll finish her, I think. Somebody'll want taking across. I couldn't tell you who.", FolkGesture.Tar));
        Add(TalkId.ShelfTaken,
            Tell("The hulk stands dry. Nothing on the shelf has moved."),
            Tell("The top, the oar blade, the doll. It does not seem right to leave them here."));
        Add(TalkId.DotHolds,
            Say(Townsfolk.Dot, "Oh, there you are! It's a long lane today. I've been carrying these up since breakfast."),
            Say(Townsfolk.Dot, "They're still warm. Isn't that strange? I'd like somebody to have one while they're warm."),
            Say(Townsfolk.Dot, "There's something up at the mill that shouts with a bell. When it stops, hold on to something."));
        Add(TalkId.DotFree,
            Say(Townsfolk.Dot, "I can see the top. I can see the top! It was only a hill all along."),
            Say(Townsfolk.Dot, "Here, the last of them. You carried mine round often enough."));
        Add(TalkId.KeyFound,
            Tell("In the broken works sits a piece that never belonged to a mill. A round end, a notch here, and here."),
            Tell("It is cracked right across, and there is fresh oil on it."));
        Add(TalkId.PosyMends,
            Say(Townsfolk.Posy, "Iron, glass, and that. Hold the lamp. Orrin? What goes first?", FolkGesture.Mend),
            Say(Townsfolk.Orrin, "I'm sure I don't know.", FolkGesture.Mend),
            Tell("Orrin's hands pick up the glass, turn it once, and set it exactly where it goes."),
            Say(Townsfolk.Posy, "...Right. Key last. It's cracked, but if I bind it as it goes in...", FolkGesture.Mend));
    }

    private void Leaving()
    {
        Add(TalkId.EngineCatches,
            Say(Townsfolk.Posy, "It's lit! Look at it! Oh, you beauty.", FolkGesture.Mend),
            Say(Townsfolk.Posy, "It needs a while to fill up. Don't let anything...", FolkGesture.LookUp),
            Say(Townsfolk.Posy, "What is that. What is THAT.", FolkGesture.Point));
        Add(TalkId.MagpieFlees,
            Tell("It drops what it was holding. Light, a great deal of it, and all of it comes to you."),
            Tell("For a moment you can hear everything that has ever been put down and forgotten."),
            Say(Townsfolk.Posy, "Your hands. You're sort of... no, it's gone. How do you feel?"),
            Say(Townsfolk.Posy, "Tell me on the train. It's ready."));
        Add(TalkId.Coats,
            Say(Townsfolk.Posy, "I found these in the end car. Traveling coats. One each, and they fit. Don't ask me."),
            Say(Townsfolk.Posy, "Well? Has anybody ever got on a train before?"));
        Add(TalkId.OrrinWhistle,
            Say(Townsfolk.Orrin, "I've had this round my neck all this time.", FolkGesture.Hold),
            Say(Townsfolk.Orrin, "I've never... is it now? I believe it's now.", FolkGesture.Hold));
        Add(TalkId.RailsEnd,
            Say(Townsfolk.Posy, "Orrin. The rails stop. Orrin, the rails STOP."),
            Say(Townsfolk.Orrin, "Yes. They do that."));
        Add(TalkId.Outside,
            Say(Townsfolk.Posy, "There's no up. I keep looking for the up."),
            Say(Townsfolk.Orrin, "I think I've been here. Isn't that a silly thing to think?"));
        Add(TalkId.PosyCars,
            Say(Townsfolk.Posy, "I brought the things from the shelf in here. They're warm. Feel them.", FolkGesture.SitTalk),
            Say(Townsfolk.Posy, "They were never warm before. Or we weren't.", FolkGesture.SitTalk));
        Add(TalkId.MemoryTop,
            Tell("The top turns, and for a moment you are somebody else, on a square you have never seen."),
            Tell("A cart is coming, too fast. You do not step aside. You tuck in, go under and come up behind it."),
            Tell("Then it is only a top."));
        Add(TalkId.MemoryOar,
            Tell("The blade is whole. You are holding it up in front of you, and something breaks against it."),
            Tell("Before it can draw back, you have already answered."),
            Tell("Then it is only half an oar."));
        Add(TalkId.MemoryDoll,
            Tell("You are on your back, with sawdust all around, and a great many people have gone quiet."),
            Tell("Then you are standing, and the one who threw you is not. They roar!"),
            Tell("Then it is only a doll."));
        Ask(TalkId.ChooseMemory,
            [
                new("The top: roll away from a blow", null),
                new("The oar blade: answer a block", null),
                new("The doll: spring up with a blow", null),
                new("Not yet", null)
            ],
            Tell("You could keep hold of one of them. What it did, your hands could do."),
            Tell("There is only enough light in you for one, for now."));
        Add(TalkId.PosySack,
            Say(Townsfolk.Posy, "You've got a look on your face. You want to try it."),
            Say(Townsfolk.Posy, "That sack's full of sand, and it's hung on a hook. Give it a shove, and mind it when it comes back."));
        Add(TalkId.PosyTomorrow,
            Say(Townsfolk.Posy, "That's them, that streak, all the way out there. We'll catch them up."),
            Say(Townsfolk.Posy, "Orrin? What day is it?"),
            Say(Townsfolk.Orrin, "It's..."),
            Say(Townsfolk.Orrin, "Do you know, I believe it's tomorrow."));
    }

    private void ByDay()
    {
        Add(TalkId.IdaDay, Say(Townsfolk.Ida, "That's never the same heron. Wystan says it is.", FolkGesture.SitTalk), Say(Townsfolk.Wystan, "It's got the same face.", FolkGesture.SitTalk));
        Add(TalkId.WystanDay, Say(Townsfolk.Wystan, "We've sat here since they put the bench in. Or they put it in because we sat here.", FolkGesture.SitTalk));
        Add(TalkId.JoryDay, Say(Townsfolk.Jory, "Pears'll be ready soon. They're always ready soon. I like soon."));
        Add(TalkId.TaceDay, Say(Townsfolk.Tace, "Everybody asks who taught me. I just picked it up, and it went.", FolkGesture.Fiddle));
        Add(TalkId.HaleDay, Say(Townsfolk.Hale, "Forty lamps. I light every one of them, and some nights I count forty-one."));
        Add(TalkId.NellDay, Say(Townsfolk.Nell, "One came addressed to 'whoever is left'. I've put it at the bottom of the pile."));
        Add(TalkId.MerrinDay, Say(Townsfolk.Merrin, "If you fall in anything, bring it here. I mean the clothes."));
        Add(TalkId.OskDay, Say(Townsfolk.Osk, "Fish? No. I've never caught a fish. It's the net I like."));
        Add(TalkId.MaudDay, Say(Townsfolk.Maud, "Nobody's needed ferrying since they built the walk. That's no reason to let a boat go."));
        Add(TalkId.DotDay, Say(Townsfolk.Dot, "Who taught me? Nobody taught me. I woke up knowing, I suppose. Doesn't everybody?"));
        Add(TalkId.OrrinDay, Say(Townsfolk.Orrin, "Lovely quiet day. We get a lot of those. The train's due out tomorrow."));
        Add(TalkId.ChandlerDay, Say(Townsfolk.Chandler, "Rope, tar, nails, lamps. If you need something else, you don't need it."));
        Ask(TalkId.PosyDay,
            [
                new("What are you working on?", Say(Townsfolk.Posy, "It was a clock. Now it's a very good box of parts.")),
                new("Do you ever feel odd?", Say(Townsfolk.Posy, "All the time. Oh, you mean lately."))
            ],
            Say(Townsfolk.Posy, "Hey, you."));
    }

    private void AtTheFair()
    {
        Add(TalkId.DotFair, Say(Townsfolk.Dot, "One each. No, go on, two each. It's the fair!"));
        Add(TalkId.IdaFair, Say(Townsfolk.Ida, "The lamps are nice. The sky wants dusting.", FolkGesture.SitTalk), Say(Townsfolk.Wystan, "It's only weather.", FolkGesture.SitTalk));
        Add(TalkId.TaceFair, Say(Townsfolk.Tace, "It wants to go faster tonight. I keep telling it no.", FolkGesture.Fiddle));
        Add(TalkId.JoryFair, Say(Townsfolk.Jory, "Did you feel that? The water in my cup went into rings. Look, there."));
        Add(TalkId.MaudFair, Say(Townsfolk.Maud, "No boats tonight. The mere's jumpy, and so am I. Eat something."));
        Add(TalkId.NellFair, Say(Townsfolk.Nell, "Somebody ought to say something. About the noise. I'll write a letter."));
        Add(TalkId.ChandlerFair, Say(Townsfolk.Chandler, "I'd have come sooner, but I was opening a parcel."));
        Add(TalkId.HaleFair, Say(Townsfolk.Hale, "All forty, and the big one! I counted. Forty-one."));
        Add(TalkId.MerrinFair, Say(Townsfolk.Merrin, "I left the sheets out. They'll be full of thistledown."));
        Add(TalkId.OskFair, Say(Townsfolk.Osk, "If there's thunder, I'm going in. If it's not thunder, I'm going in faster."));
    }

    private void GrownFaint()
    {
        Add(TalkId.IdaFaint, Say(Townsfolk.Ida, "Wystan was here just now. I'm keeping the place.", FolkGesture.SitTalk));
        Add(TalkId.WystanFaint, Say(Townsfolk.Wystan, "It's got the same...", FolkGesture.SitTalk), Tell("The rest of it does not come."));
        Add(TalkId.TaceFaint, Say(Townsfolk.Tace, "I had a tune.", FolkGesture.Fiddle), Tell("The bow goes back and forth. There is no sound."));
        Add(TalkId.NellFaint, Say(Townsfolk.Nell, "One for... one for..."), Tell("The letter Nell is holding has nothing written on it."));
        Add(TalkId.HaleFaint, Say(Townsfolk.Hale, "Forty. Thirty-one. Twelve. I'll start again.", FolkGesture.Lantern));
    }

    private void Oddities()
    {
        Add(TalkId.BlindDoor, Tell("A good stout door with a worn latch. Behind it is the wall."));
        Add(TalkId.NoDoor, Tell("There are windows, a step and a mat. There is no door."), Say(Townsfolk.Posy, "There was. I've knocked on it."));
        Add(TalkId.Slate, Tell("On the slate, in chalk: bread, reeds, pegs, box. It is not anybody's handwriting."));
        Add(TalkId.MissingNumber, Tell("Six. Eight. There is not so much as a gap between them."));
        Add(TalkId.Lintel, Tell("There is a date over the door. The harder you look, the less you can say which."));
        Add(TalkId.BoxDay, Tell("A small box with a brass key in its side. It is not dusk yet."));
        Add(TalkId.BoxLid, Tell("The box is warm, though nobody has touched it."));
        Add(TalkId.DotEmpty, Say(Townsfolk.Dot, "Out already? That's the spirit. Here, there's plenty more."));
        Add(TalkId.PosyHalf, Say(Townsfolk.Posy, "They're on the Long Walk already. It's the only way over. Don't stop!", FolkGesture.Point));
        Add(TalkId.PosyWaits, Say(Townsfolk.Posy, "I'll hold the light. You do the hitting."));
        Ask(TalkId.PaintTrain,
            [new("Pear green"), new("Lake blue"), new("Brick red"), new("Lamp yellow"), new("Heron gray"), new("Plum"), new("Leave it as it is")],
            Tell("There are more tins of paint in the shed than anybody can have bought. Which one?"));
        Ask(TalkId.NameTrain,
            [new("The Tomorrow"), new("The Long Way Round"), new("The Lamplighter"), new("The Gray Heron"), new("The Thirteenth Turn"), new("The Warm Loaf"), new("Decide later")],
            Say(Townsfolk.Posy, "It wants a name on the side. What do we call it?"));
        Ask(TalkId.RenameTrain,
            [new("The Tomorrow"), new("The Long Way Round"), new("The Lamplighter"), new("The Gray Heron"), new("The Thirteenth Turn"), new("The Warm Loaf"), new("Decide later")],
            Say(Townsfolk.Posy, "Another one? It's only paint. What do we call it?"));
    }

    // Those who only live in the town know nothing of the story, and are not to sound as if they did.
    private void PassingBy()
    {
        Add(TalkId.BessDay, Say(Townsfolk.Bess, "Three pairs of socks, and every one of them odd. I've stopped asking whose."));
        Add(TalkId.OdoDay, Say(Townsfolk.Odo, "I walk down so that I can walk back up. It's the up I like."), Say(Townsfolk.Odo, "Don't tell my knees."));
        Add(TalkId.TildaDay, Say(Townsfolk.Tilda, "I sweep it out, and it comes back in. We've an understanding, me and the dust."));
        Add(TalkId.GilDay, Say(Townsfolk.Gil, "This is going up. The one I took up yesterday is coming down. It's mostly the same basket."));
        Add(TalkId.HobDay, Say(Townsfolk.Hob, "See that roof? Leans a bit to the left."), Say(Townsfolk.Hob, "I leaned with it for a year before I noticed."));
        Add(TalkId.WinnieDay, Say(Townsfolk.Winnie, "I've come out for something. It'll come to me."), Say(Townsfolk.Winnie, "I'll just walk about until it does."));
        Add(TalkId.AviceDay, Say(Townsfolk.Avice, "There's a table free by the window. There's always a table free by the window."));
        Add(TalkId.RafeDay, Say(Townsfolk.Rafe, "I'm building a boat. This is the thinking part."), Say(Townsfolk.Rafe, "I've been at the thinking part a good while."));
        Add(TalkId.LinnetDay, Say(Townsfolk.Linnet, "I'm not running. I'm walking, only quicker."));
        Add(TalkId.PimDay, Say(Townsfolk.Pim, "If you stand still, the ducks come."), Say(Townsfolk.Pim, "I can't do it yet. The still bit."));
        Add(TalkId.SorrelDay, Say(Townsfolk.Sorrel, "The beans have gone up the wrong pole again. I've decided it's the right pole."));
        Add(TalkId.CuthbertDay, Say(Townsfolk.Cuthbert, "I had a chair out here. Then I found I was standing anyway, so I gave the chair away."));
        Add(TalkId.GretaDay, Say(Townsfolk.Greta, "It went in blue and it came out green. I've told everybody it was meant to be green."));
        Add(TalkId.BarnabyDay, Say(Townsfolk.Barnaby, "It holds water, if that's what you want to know. It won't hold still, but it holds water."));
        Add(TalkId.BessFair, Say(Townsfolk.Bess, "I've got my good apron on. It's the same as the other one, but I know."));
        Add(TalkId.OdoFair, Say(Townsfolk.Odo, "I've seen every one of these, I should think. This is the best one. It's always the best one."));
        Add(TalkId.TildaFair, Say(Townsfolk.Tilda, "Crumbs! Everywhere! Oh, it's going to be a lovely morning."));
        Add(TalkId.GilFair, Say(Townsfolk.Gil, "I carried every one of those stalls up here. Nobody's said yet who's carrying them down."));
        Add(TalkId.HobFair, Say(Townsfolk.Hob, "You can see every slate by these lamps. That one's mine. And that one."));
        Add(TalkId.WinnieFair, Say(Townsfolk.Winnie, "I've remembered what I came out for! It was this."));
        Add(TalkId.AviceFair, Say(Townsfolk.Avice, "I've shut the tea room. There's a note on the door. It says 'open'."));
        Add(TalkId.RafeFair, Say(Townsfolk.Rafe, "I was going to sail her round for the fair. Next time, maybe. She wants a bottom."));
        Add(TalkId.LinnetFair, Say(Townsfolk.Linnet, "I've had two buns. I'm only telling you about the one."));
        Add(TalkId.PimFair, Say(Townsfolk.Pim, "Did you see me? I stood still for a whole song."));
        Add(TalkId.SorrelFair, Say(Townsfolk.Sorrel, "That's my marrow, on the end. It didn't win. It's not that sort of marrow."));
        Add(TalkId.CuthbertFair, Say(Townsfolk.Cuthbert, "A lot of people, isn't it? I came early, so I could get used to them one at a time."));
        Add(TalkId.GretaFair, Say(Townsfolk.Greta, "Those ribbons are mine. That's yellow. It was meant to be, too."));
        Add(TalkId.BarnabyFair, Say(Townsfolk.Barnaby, "Elderflower, out of my own barrel. Have a cup. Have two, it only leaks if you stop."));
    }

    private void AtTheirDoors()
    {
        Add(TalkId.PerrinDay, Say(Townsfolk.Perrin, "The plaits are mine. Over, under, over."), Say(Townsfolk.Perrin, "Dot says rolls before long. I don't like to rush it."));
        Add(TalkId.AlwinDay, Say(Townsfolk.Alwin, "Somebody's been watering that window box of yours. It wasn't me."), Say(Townsfolk.Alwin, "Best tenants I've ever had, you are."));
        Add(TalkId.MarnieDay, Say(Townsfolk.Marnie, "The year of the two marrows? Third shelf, behind the teapot."), Say(Townsfolk.Marnie, "Don't tidy it. I'd never find a thing again."));
        Add(TalkId.FennerDay, Say(Townsfolk.Fenner, "It was going to be a dog, for the well. Then it got a mane."), Say(Townsfolk.Fenner, "You don't argue with stone. It's had longer to think."));
        Add(TalkId.TobitDay, Say(Townsfolk.Tobit, "The post's right, and the platform's right. Mine at home hasn't any hands."), Say(Townsfolk.Tobit, "That one's never been wrong either."));
        Add(TalkId.CorwinDay, Say(Townsfolk.Corwin, "I've run up the flag for mist. And look, there's the mist."), Say(Townsfolk.Corwin, "You get a feeling for it."));
        Add(TalkId.HesterDay, Say(Townsfolk.Hester, "The right money's in the box, and the eggs are all still here."), Say(Townsfolk.Hester, "You tell me. I've stopped counting out loud."));
        Add(TalkId.OsgoodDay, Say(Townsfolk.Osgood, "The brown one's the clever one. She's worked out the gate."), Say(Townsfolk.Osgood, "She hasn't worked out what for."));
        Add(TalkId.IsoldeDay, Say(Townsfolk.Isolde, "Alder for the fish. Apple only if there's company."), Say(Townsfolk.Isolde, "No, I can't stand the stuff. I like the fire."));
        Add(TalkId.BasilDay, Say(Townsfolk.Basil, "There goes the heron. North. I'll write that down."), Say(Townsfolk.Basil, "I've never once had to write down south."));
        Add(TalkId.EddaDay, Say(Townsfolk.Edda, "Hold still. You've grown a hand longer in the arm, or the coat's thought better of it."), Say(Townsfolk.Edda, "Mind the draft. It's about the same either way."));
        Add(TalkId.BettanyDay, Say(Townsfolk.Bettany, "You look like somebody with a question. Have a lemonade."), Say(Townsfolk.Bettany, "There. That was the advice."));
        Add(TalkId.AldousDay, Say(Townsfolk.Aldous, "Somebody ordered a kettle as big as a barrel. I polish it on Sundays, in case they come by."));
        Add(TalkId.YaraDay, Say(Townsfolk.Yara, "This one came out crooked. I'm keeping it."), Say(Townsfolk.Yara, "The straight ones can look after themselves."));
        Add(TalkId.FerrisDay, Say(Townsfolk.Ferris, "The torn sheets make the best kites. They've already somewhere to let the wind out."));
        Add(TalkId.OrlaDay, Say(Townsfolk.Orla, "I've told the bees about you. Only the nice things."), Say(Townsfolk.Orla, "They did ask about the rest."));
        Add(TalkId.SilasDay, Say(Townsfolk.Silas, "There's a gap there, and one there, and one behind you."), Say(Townsfolk.Silas, "You can't have gaps without a hedge. People forget that."));
        Add(TalkId.RonanDay, Say(Townsfolk.Ronan, "Blue's a good color for a door."), Say(Townsfolk.Ronan, "That's all. I only say it now and then."));
        Add(TalkId.ElsbethDay, Say(Townsfolk.Elsbeth, "I've painted every sign in this town, and never a door. Don't bring it up."));
        Add(TalkId.IngramDay, Say(Townsfolk.Ingram, "I'd got the whole town in, down to the well. Then somebody moved a bench."));
        Add(TalkId.MerleDay, Say(Townsfolk.Merle, "For a cough, mint. For a sore knee, mint. For worry, mint, but hot."));
        Add(TalkId.SunnivaDay, Say(Townsfolk.Sunniva, "Lessons are over. Somebody asked what comes after the last number."), Say(Townsfolk.Sunniva, "We've all gone off to think."));
        Add(TalkId.ThaneDay, Say(Townsfolk.Thane, "Nothing came out of the mist today. Nothing yesterday, either."), Say(Townsfolk.Thane, "There's a second chair, if you'd like to see it not come."));
        Add(TalkId.MabelDay, Say(Townsfolk.Mabel, "That was the third board from the rail. You lean to the left when you walk."), Say(Townsfolk.Mabel, "They tell me everything, boards."));
        Add(TalkId.LeopoldDay, Say(Townsfolk.Leopold, "There's a corner here that wasn't on Tuesday's map."), Say(Townsfolk.Leopold, "Tuesday's map is right, too. I was very careful."));
        Add(TalkId.PhilippaDay, Say(Townsfolk.Philippa, "If you see a traveler, I've three rooms, all aired."), Say(Townsfolk.Philippa, "You'd know one by the bags, I expect."));
        Add(TalkId.CoralieDay, Say(Townsfolk.Coralie, "Green glass goes with green glass. The blue won't go with anything. I've asked it."));
        Add(TalkId.AgnesDay, Say(Townsfolk.Agnes, "Small jerseys, these. They're for the ducks."), Say(Townsfolk.Agnes, "They haven't said no."));
        Add(TalkId.BarrowDay, Say(Townsfolk.Barrow, "Keep it down. They're listening. The fish, I mean."));
        Add(TalkId.TuckDay, Say(Townsfolk.Tuck, "That's Barrow. I'm Tuck. People ask."), Say(Townsfolk.Tuck, "Well. They would, if they were up."));
        Add(TalkId.LucanDay, Say(Townsfolk.Lucan, "The long pipe's flat when it's damp, so the whole house is flat when it's damp."), Say(Townsfolk.Lucan, "You get to like it."));
        Add(TalkId.PellDay, Say(Townsfolk.Pell, "Going anywhere nice?"), Say(Townsfolk.Pell, "No. No, nobody ever is. Sit down, it won't take a minute."));
        Add(TalkId.IsauraDay, Say(Townsfolk.Isaura, "It's the same water. I check every day."), Say(Townsfolk.Isaura, "It's only the picture that keeps changing."));
        Add(TalkId.DunstanDay, Say(Townsfolk.Dunstan, "One ring for mist, one for storms, and one for supper."), Say(Townsfolk.Dunstan, "It's the same ring. You soon learn."));
    }

    private void OutForTheFair()
    {
        Add(TalkId.PerrinFair, Say(Townsfolk.Perrin, "The plaits went first. I counted them. I'm allowed to count now, as well."));
        Add(TalkId.AlwinFair, Say(Townsfolk.Alwin, "Every one of those lanterns hangs on my rope. People will look at the lanterns, though."));
        Add(TalkId.MarnieFair, Say(Townsfolk.Marnie, "Buns, forty. Lanterns, plenty. It's all going in the ledger. One of the ledgers."));
        Add(TalkId.FennerFair, Say(Townsfolk.Fenner, "Good steps, these. Nobody's looked at them all evening. That's how you know."));
        Add(TalkId.TobitFair, Say(Townsfolk.Tobit, "I've left the clocks to themselves tonight. They'll want to know what time I call this."));
        Add(TalkId.CorwinFair, Say(Townsfolk.Corwin, "Plenty of water under the quay tonight. I checked. You never really stop checking."));
        Add(TalkId.HesterFair, Say(Townsfolk.Hester, "I came with four dozen eggs, and I'm going home with five. It's been a good fair."));
        Add(TalkId.OsgoodFair, Say(Townsfolk.Osgood, "Hens don't care for lanterns. One of us will have to tell them about it, gently."));
        Add(TalkId.IsoldeFair, Say(Townsfolk.Isolde, "Eleven cats came down with me tonight. I only know nine of them."));
        Add(TalkId.BasilFair, Say(Townsfolk.Basil, "It's too loud for birds, so I'm watching the people. They come back, mostly."));
        Add(TalkId.EddaFair, Say(Townsfolk.Edda, "Half the town's walking about in my hems. I haven't looked anybody in the face yet."));
        Add(TalkId.BettanyFair, Say(Townsfolk.Bettany, "I've only ever seen people halfway. They look different when they've arrived."));
        Add(TalkId.AldousFair, Say(Townsfolk.Aldous, "Every pot at this fair is one of mine. The dent's mine as well. I'm fond of the dent."));
        Add(TalkId.YaraFair, Say(Townsfolk.Yara, "That's my jug they're pouring from. My mark's on the bottom. I don't remember the jug."));
        Add(TalkId.FerrisFair, Say(Townsfolk.Ferris, "I was going to fly one tonight. But there's one on my roof already, and I'd only make it jealous."));
        Add(TalkId.OrlaFair, Say(Townsfolk.Orla, "I'll have to remember all this for the bees. Who came, and who wore what. They're very particular."));
        Add(TalkId.SilasFair, Say(Townsfolk.Silas, "I told the goat there was a fair on. It looked at me, and went on chewing the roof."));
        Add(TalkId.RonanFair, Say(Townsfolk.Ronan, "We went out by different doors and got here together. It works every time."));
        Add(TalkId.ElsbethFair, Say(Townsfolk.Elsbeth, "F, A, I, R. Four letters, and people came. That's a good sign."));
        Add(TalkId.IngramFair, Say(Townsfolk.Ingram, "If they'd all stand still a moment, I could get them in. No? I'll leave tonight out, then."));
        Add(TalkId.MerleFair, Say(Townsfolk.Merle, "I was asked to bring something that isn't mint. It's parsley. There may be some mint in it."));
        Add(TalkId.SunnivaFair, Say(Townsfolk.Sunniva, "I set them to count the lanterns. I've had six answers so far, and I like every one of them."));
        Add(TalkId.ThaneFair, Say(Townsfolk.Thane, "I've left the lantern lit up there. If anybody does come, they'll think I'm in."));
        Add(TalkId.MabelFair, Say(Townsfolk.Mabel, "Stone! It doesn't say a word when you walk on it. I don't know how people stand it."));
        Add(TalkId.LeopoldFair, Say(Townsfolk.Leopold, "With the stalls up it all comes out wider. I'll need another sheet."));
        Add(TalkId.PhilippaFair, Say(Townsfolk.Philippa, "Not one stranger here, and I've looked twice. Well. The rooms will keep."));
        Add(TalkId.CoralieFair, Say(Townsfolk.Coralie, "I hung some shells up by the water, for the sound. Now I keep thinking somebody's at the door."));
        Add(TalkId.AgnesFair, Say(Townsfolk.Agnes, "Has Pim eaten? He'll say he has. Give him a bun, and watch his face."));
        Add(TalkId.BarrowFair, Say(Townsfolk.Barrow, "So this is what everybody does with the light on."));
        Add(TalkId.TuckFair, Say(Townsfolk.Tuck, "I've met nine people tonight. That's most of them, I should think."));
        Add(TalkId.LucanFair, Say(Townsfolk.Lucan, "That's one of my fiddles. It was slower when I made it."));
        Add(TalkId.PellFair, Say(Townsfolk.Pell, "Half the heads here are mine. I'm saying nothing about the teeth."));
        Add(TalkId.IsauraFair, Say(Townsfolk.Isaura, "I don't do evenings. By the time I've mixed the dark, it's darker."));
        Add(TalkId.DunstanFair, Say(Townsfolk.Dunstan, "I've tied the bell up for the night. If there's supper, somebody will have to shout."));
    }

    private TalkLine Say(Townsfolk who, string text, FolkGesture gesture = FolkGesture.Talk)
        => new(who, text, gesture);

    private TalkLine Tell(string text)
        => new(null, text);

    private void Add(TalkId id, params TalkLine[] lines)
        => talks.Add(id, new TalkDefinition(lines, []));

    private void Ask(TalkId id, TalkChoice[] choices, params TalkLine[] lines)
        => talks.Add(id, new TalkDefinition(lines, choices));
}
