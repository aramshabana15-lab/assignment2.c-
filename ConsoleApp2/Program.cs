// See https://aka.ms/new-console-template for more information
/*
 
q1:
double[] prices= {25.5, 40.0, 33.75};
console.WriteLine(prices[1]);

q2:
int[,] shelfCopies = 
{
{3,5};
{1,4};
};

q3:
static void PrintWelcomeMessage(){
Console.WriteLine("Welcome to the library!");
}
int main(){
PrintWelcomeMessage();
}

q4:
static void PrintBookTitle(string title){
Console.WriteLine($"Book title: {title}")
}
int main(){
PrintBookTitle("clean code")
}

q5:
static void AddBonusPages(int pages){
pages += 50;
}
int main(){
int pages=400;
AddBonusPages(400);
Console.WriteLine(pages);
}
expected value=400 because int is a value type and is passed by value by default.

q6:
static void ApplyDiscount(double[] prices){
price[0] -= 5;
}
int main(){
double[] prices= {25.5,40.0};
ApplyDiscount(prices);
Console.WriteLine(prices[0]);
}
expected 20.5 because arrays are reference type and passing by value copies.

q7:
static void AddBonusPagesByRef(ref int pages){
pages +=50;
}
int main(){
int pages=400;
AddBonusPagesByRef(ref pages);
Console.WriteLine(pages);}
output=450
ref passes the variable memory location dirctely rather than copy of its value

q8:
static void ReplaceArray(ref double[] prices){
prices= new double[] {10.0, 12.5, 15.0};
}
int main(){
double[] prices= {25.5,40.0};
ReplaceArray(ref prices);
Console.WriteLine(prices.length);
}

q9:
static void PrintBookInfo(string title, int pages=300){
ConsoleWriteLine($"Title: {title}, Pages: {Pages}");
}
int main(){
PrintBookInfo("The pragmatic programmer");
PrintBookInfo("Domain-Driven design",560);
}

q10:
PrintBookInfo(pages: 464, title:"Refactoring");
 */
