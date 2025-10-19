class Calculator : ICalculation
{
    public double Calculate(double num1, double num2, string operation)
    {
        switch (operation)
        {
            case "+":
            case "toplmaq":
                return num1 + num2;
            
            case "-":
            case "cixmaq":
                return num1 - num2;
            
            case "*":
            case "vurmaq":
                return num1 * num2;
            
            case "/":
            case "bolmek":

                return num1 / num2;
            
            default:
                return 0;
        }
    }
}

