using System.Globalization;
using System.Text.RegularExpressions;

namespace ReGan
{
    public class Token
    {
        public required Match MatchValue { get; set; }
        public required string Type { get; set; }
        public int Position { get; set; }
        public int Priority
        {
            get
            {
                switch (MatchValue.Value)
                {
                    case "+":
                    case "-":
                        return 1;
                    case "*":
                    case "/":
                        return 2;
                    case "^":
                        return 3;
                    default:
                        return 0;
                }
            }
        }
        public bool IsRightAssociative => MatchValue.Value == "^";
    }
    public class Calculator
    {
        public static List<Token> MakeRPN(List<Token> Tokens)
        {
            Stack<Token> stack = new Stack<Token>();
            var rpn = new List<Token>();
            foreach (var token in Tokens)
            {
                switch (token.Type)
                {
                    case "chislo":
                        rpn.Add(token);
                        break;
                    case "operator":
                        while (stack.Count > 0 && stack.TryPeek(out var topToken) && topToken.Type == "operator"
                            && (topToken.IsRightAssociative ? topToken.Priority > token.Priority : topToken.Priority >= token.Priority))
                        {
                            rpn.Add(stack.Pop());
                        }
                        stack.Push(token);
                        break;
                    case "left_skobka":
                        stack.Push(token);
                        break;
                    case "right_skobka":
                        while (stack.Count > 0 && stack.TryPeek(out var topToken) && topToken.Type != "left_skobka")
                        {
                            rpn.Add(stack.Pop());
                        }
                        if (stack.Count == 0)
                        {
                            Console.WriteLine("Лишние правые скобки");
                            return rpn;
                        }
                        else
                        {
                            stack.Pop();
                        }
                        break;
                }
            }
            while (stack.Count > 0)
            {
                rpn.Add(stack.Pop());
            }
            return rpn;
        }

        public static string CalcRPN(List<Token> rpn)
        {
            Stack<double> stack = new Stack<double>();
            foreach (var token in rpn)
            {
                if (token.Type == "chislo")
                {
                    stack.Push(Convert.ToDouble(token.MatchValue.Value, CultureInfo.InvariantCulture));
                }
                else if (token.Type == "operator")
                {
                    double d1, d2;
                    if (stack.Count < 2)
                    {
                        Console.WriteLine("Пустой стек/Лишний оператор");
                    }
                    else
                    {
                        d2 = stack.Pop();
                        d1 = stack.Pop();
                        double result = 0;
                        switch (token.MatchValue.Value)
                        {
                            case "-":
                                result = d1 - d2;
                                stack.Push(result);
                                break;
                            case "+":
                                result = d1 + d2;
                                stack.Push(result);
                                break;
                            case "*":
                                result = d1 * d2;
                                stack.Push(result);
                                break;
                            case "/":
                                if (d2 == 0)
                                {
                                    return "ERROR - Деление на ноль";
                                }
                                result = d1 / d2;
                                stack.Push(result);
                                break;
                            case "^":
                                result = Math.Pow(d1, d2);
                                stack.Push(result);
                                break;
                            default:
                                return "ERROR - Неизвестный оператор";
                        }
                        ;
                    }
                }
            }
            if (stack.Count > 0)
            {
                return Convert.ToString(stack.Pop());
            }
            else
            {
                return "ERROR";
            }
        }
        public static string Calculate(string vvod)
        {
            var patterns = new Dictionary<string, Regex>()
        {
            { "chislo",         new Regex(@"\d+(\.\d+)?") },
            { "operator",       new Regex(@"[-+*/^]") },
            { "left_skobka",    new Regex(@"\(") },
            { "right_skobka",   new Regex(@"\)") },
        };

            var allTokens = new List<Token>();

            foreach (var pattern in patterns)
            {
                var matches = pattern.Value.Matches(vvod);
                foreach (Match match in matches)
                {
                    if (match.Success)
                    {
                        allTokens.Add(new Token
                        {
                            MatchValue = match,
                            Type = pattern.Key,
                            Position = match.Index,
                        });
                    }
                }
            }
            allTokens.Sort((a, b) => a.Position.CompareTo(b.Position));
            var rpn = MakeRPN(allTokens);
            return CalcRPN(rpn);
        }
    }
}
