public class Instruction
{
    public OpCodes OpCode;
    public object Operand;

    public Instruction(OpCodes opCode, object operand)
    {
        OpCode = opCode;
        Operand = operand;
    }

    public Instruction(OpCodes opCode)
    {
        OpCode = opCode;
    }
}