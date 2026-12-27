namespace Markwardt.LingeringSky;

/// <summary>What one sees who stops at a door and looks, by the number beside it.</summary>
internal sealed class DoorWords
{
    private readonly Dictionary<int, string> words = new()
    {
        [1] = "The door to the water stands open. The bench has been kept dusted, in case somebody needs to cross.",
        [2] = "Baskets, all of them somebody else's. On the shelf by the door sits a parcel with no name on it.",
        [3] = "There are eleven notes on the shutters, all in the same hand. The newest one disagrees with the others.",
        [4] = "It is the cleanest step in town. You find that you have wiped your feet already.",
        [5] = "Forty marks on a board, one for each lamp, and one more that is very small.",
        [6] = "It smells the way it did yesterday. Whoever did the plaits was allowed to.",
        [8] = "Three rooms, one on top of the other. The walking sticks by the door have all been somewhere.",
        [9] = "The clock over the door is right. The pigeons beside it have retired and do not care.",
        [10] = "Rope on every hook. Somebody has watered the window boxes, and will tell you that nobody did.",
        [11] = "The slate says tea. There is only the one kind, and it is a good one.",
        [12] = "One of every slate and every tile there is, so that people can choose. There is a bucket under the spare bed.",
        [13] = "The house has turned its back to the lane. Behind every window there are ledgers, in no order at all.",
        [14] = "There is a date over the door. You read it twice, and it is not the same one.",
        [15] = "It smells of tar and string. In the evening the glass balls light up all by themselves.",
        [16] = "Chalk marks climb the wall, a finger apart. Not all of them go up.",
        [17] = "The roof has been to sea, keel down, and has not been told that it is over.",
        [18] = "EGGS, says the box. There is always the right money in it, and there are always too many eggs left.",
        [19] = "Alder smoke, and five cats who live elsewhere and are only looking.",
        [20] = "The last dry ground. Somebody up there is writing down a heron.",
        [21] = "A dress stands in the window and waits for somebody. The door is here today.",
        [22] = "Lemonade, says the one board. Advice, says the other. They come to the same thing.",
        [23] = "A music stand lives out here in all weathers. The page on it says: slower.",
        [24] = "The pans are ringing, so the wind is in the west. Nobody has fetched the kettle.",
        [25] = "The curtains are so white that you squint. There is one basket at the bottom that never gets any lighter.",
        [26] = "The wall is every color up to the height of an arm. The cloths above are exactly what they were meant to be.",
        [27] = "There is a barrel by the gate with a cushion in it. It is still warm.",
        [28] = "A row of jugs that lean, or lack a handle, or have one too many. They have the best place in the sun.",
        [29] = "Sheets of paper dry under the eaves. The one that got away is up on the roof, with a tail.",
        [30] = "It smells of pears that will be ready soon. The bees face south and have been told to.",
        [31] = "There is a basket of odd socks by the door, with a sign: yours? One of them might be.",
        [32] = "Nobody lives here. Everybody comes by. The troughs are full, and it is warm by the wall.",
        [33] = "Six hives in six colors, so that everyone finds home. Somebody has been talking to them.",
        [34] = "A gate, and no fence. The goat came over the roof and was not asked.",
        [35] = "One door is blue and one is green. It is best to knock on both.",
        [36] = "The beans have reached the chimney and are thinking about it. The scarecrow has the better coat.",
        [37] = "The whole town is on the loom, down to this door. A corner has been taken out again.",
        [38] = "Everything here smells of mint. One bottle, on the top shelf, does not.",
        [39] = "The globe in the window has only the town on it. The rest is painted blue, very carefully.",
        [40] = "Two chairs face the mist. One of them has been sat in.",
        [41] = "One board in the front step is new. It does not creak yet, so nobody knows that you are here.",
        [42] = "The stilts are higher than anyone else's, by a little and then by a little more. There is one telescope.",
        [43] = "There are maps of Lullmere behind the glass. This door is on all of them, in three different places.",
        [44] = "A drawing of a boat is pinned to the wall. It is a very good drawing.",
        [45] = "Three doors, three colors, three bunches of flowers, all of them fresh. The key board is full.",
        [46] = "Shells, as high as somebody could reach, and then a little higher, where somebody held the ladder.",
        [47] = "The jerseys on the line are very small. The ducks have a house of their own and are not in it.",
        [48] = "The shutters are closed. A lantern is still warm, and somebody next door's ducks have moved in.",
        [49] = "The house hums, all of it on one chord. You are leaning before you notice.",
        [50] = "There is a chair, and a mirror. Are you going anywhere nice?",
        [51] = "The mere, the mere and the mere again, hung up to dry. No two of them are the same water.",
        [52] = "The bell is as big as a bathtub. It rings for mist, for storms and for supper, and you cannot tell which.",
        [53] = "The rail is worn to a shine, all the way round. There are no chairs, and nobody has asked for one.",
        [54] = "Rope, lanterns, corks and a drawer for each kind of screw. Somebody in there has a name, if you asked."
    };

    /// <summary>The words for every door.</summary>
    public IReadOnlyDictionary<int, string> All => words;

    /// <summary>Gets the words for a door.</summary>
    /// <param name="number">The number beside it.</param>
    /// <returns>The words, or nothing when no door has that number.</returns>
    public string this[int number] => words.GetValueOrDefault(number, "");
}
