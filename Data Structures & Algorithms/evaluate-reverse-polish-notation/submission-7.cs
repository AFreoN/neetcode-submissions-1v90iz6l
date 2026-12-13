public class Solution {
    public int EvalRPN(string[] tokens) {
        
        int stackSize = (tokens.Length + 1) / 2;
        Span<int> stack = stackSize <= 127 ? stackalloc int[stackSize] : new int[stackSize];
        int top = 0;

        foreach(string token in tokens)
        {
            if(int.TryParse(token, out int value)) stack[top++] = value;
            else{
                int right = stack[--top];
                int left = stack[--top];
                stack[top++] = GetCalculatedValue(left, right, token);
            }
        }
        
        return stack[0];

        static int GetCalculatedValue(int v1, int v2, string operation) => operation switch{
            "+" => v1 + v2,
            "-" => v1 - v2,
            "*" => v1 * v2,
            "/" => v1 / v2,
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null)
        };
    }
}
