namespace Markwardt.LingeringSky;

/// <summary>Packs the inputs of consecutive ticks into columns of changes, and unpacks them.</summary>
internal sealed class InputCodec
{
    /// <summary>Writes inputs into a batch.</summary>
    /// <param name="batch">The batch to write into.</param>
    /// <param name="firstTick">The tick of the first input.</param>
    /// <param name="inputs">The inputs of that tick and those after it.</param>
    public void Encode(InputBatch batch, int firstTick, IReadOnlyList<PlayerInput> inputs)
    {
        batch.FirstTick = (uint)firstTick;
        PlayerInput last = default;

        foreach (PlayerInput input in inputs)
        {
            batch.Buttons.Add(input.Buttons - last.Buttons);
            batch.MoveX.Add(input.MoveX - last.MoveX);
            batch.MoveZ.Add(input.MoveZ - last.MoveZ);
            batch.Target.Add(input.Target - last.Target);
            batch.Command.Add(input.Command - last.Command);
            last = input;
        }
    }

    /// <summary>Reads the inputs of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <returns>The inputs, cleaned of anything a player could not have pressed, or none when the batch makes no sense.</returns>
    public IReadOnlyList<PlayerInput> Decode(InputBatch batch)
    {
        int count = batch.Buttons.Count;

        if (count > NetConfig.MaxInputs || batch.MoveX.Count != count || batch.MoveZ.Count != count || batch.Target.Count != count || batch.Command.Count != count)
        {
            return [];
        }

        List<PlayerInput> inputs = new(count);
        int buttons = 0;
        int moveX = 0;
        int moveZ = 0;
        int target = 0;
        int command = 0;

        for (int index = 0; index < count; index++)
        {
            unchecked
            {
                buttons += batch.Buttons[index];
                moveX += batch.MoveX[index];
                moveZ += batch.MoveZ[index];
                target += batch.Target[index];
                command += batch.Command[index];
            }

            inputs.Add(new PlayerInput { Buttons = (InputButtons)buttons, MoveX = moveX, MoveZ = moveZ, Target = target, Command = (CommandCode)command }.Sanitize());
        }

        return inputs;
    }
}
