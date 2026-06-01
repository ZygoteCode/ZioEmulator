using System.Collections.Generic;

public class Core
{
    public Stack<object> VMStack;
    public int Index;

    private List<Instruction> instructions;
    private Dictionary<OpCodes, OpCodeHandler> RegisteredHandlers;

    public Core(List<Instruction> instrs)
    {
        VMStack = new Stack<object>();
        instructions = instrs;
        RegisteredHandlers = new Dictionary<OpCodes, OpCodeHandler>();
        RegisterOpCode();
    }

    private void RegisterOpCode()
    {
        RegisteredHandlers.Add(OpCodes.Add, new Add());
        RegisteredHandlers.Add(OpCodes.Sub, new Sub());
        RegisteredHandlers.Add(OpCodes.Div, new Div());
        RegisteredHandlers.Add(OpCodes.Mul, new Mul());
        RegisteredHandlers.Add(OpCodes.Ret, new Ret());
        RegisteredHandlers.Add(OpCodes.Xor, new Xor());
        RegisteredHandlers.Add(OpCodes.Clt, new Clt());
        RegisteredHandlers.Add(OpCodes.Ldstr, new Ldstr());
        RegisteredHandlers.Add(OpCodes.Nop, new Nop());
        RegisteredHandlers.Add(OpCodes.Ldnull, new Ldnull());
        RegisteredHandlers.Add(OpCodes.Rem, new Rem());
        RegisteredHandlers.Add(OpCodes.Pop, new Pop());
        RegisteredHandlers.Add(OpCodes.Ldlen, new Ldlen());
        RegisteredHandlers.Add(OpCodes.Shl, new Shl());
        RegisteredHandlers.Add(OpCodes.Shr, new Shr());
        RegisteredHandlers.Add(OpCodes.And, new Shr());
        RegisteredHandlers.Add(OpCodes.Or, new Or());
        RegisteredHandlers.Add(OpCodes.Not, new Not());
        RegisteredHandlers.Add(OpCodes.Ldc_I4, new Ldc_I4());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_0, new Ldc_I4_0());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_1, new Ldc_I4_1());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_2, new Ldc_I4_2());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_3, new Ldc_I4_3());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_4, new Ldc_I4_4());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_5, new Ldc_I4_5());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_6, new Ldc_I4_6());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_7, new Ldc_I4_7());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_8, new Ldc_I4_8());
        RegisteredHandlers.Add(OpCodes.Ldc_I4_M1, new Ldc_I4_M1());
    }

    public object Execute()
    {
        while (instructions.Count > Index)
        {
            Instruction instruction = instructions[Index];
            OpCodeHandler registredInstruction = RegisteredHandlers[instruction.OpCode];

            registredInstruction.ExecuteInstruction(this, instruction);
        }

        return VMStack.Count != 0 ? VMStack.Pop() : null;
    }
}