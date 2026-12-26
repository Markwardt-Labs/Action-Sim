namespace Markwardt.ActionSim;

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
