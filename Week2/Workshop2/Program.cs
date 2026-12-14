namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----
         
            // TODO 1: declare a variable called userName that holds your name.
            //         Text needs the type string.
            string userName = "Siddhartha";
            // TODO 2: declare a variable called luckyNumber holding your
            //         favourite single-digit number. A whole number is int.
            int luckyNumber =11;
            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            //         Use string interpolation, not the + operator.
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");

            // ---- Task 2: constants and methods ----
            // TODO 1: create a new Circle object called circle. 
            Circle circle = new Circle();   

            // TODO 2: call the Area method on circle, passing in 5.0 as the radius.
            //         Store the result in a variable called area.                  
            double area = circle.Area(5.0); 

            // TODO 3: call the Perimeter method on circle, passing in 5.0 as the radius.                   
            //         Store the result in a variable called perimeter. 
            double perimeter = circle.Perimeter(5.0);

            // TODO 4: print ONE line that reads exactly:
            //         A circle with radius 5 has area <area> and perimeter <perimeter>.
            //         Use string interpolation, not the + operator.                            
            Console.WriteLine($"A circle with radius 5 has area {area} and perimeter {perimeter}.");        


        }
    }
}





