int score = 0;
void AskQuestion(string Question, string A, string B, string C, string D, string Answer)
{
  Console.WriteLine($"{Question}\nA) {A}\nB) {B}\nC) {C}\nD) {D}\nChoose your answer (A,B,C or D)");
  string answer = Console.ReadLine();
  if (answer == Answer)
  {
    Console.WriteLine("That is the correct option.");
    score++;
  }
  else
  {
    Console.WriteLine("Sorry but that's wrong");    
  }
}


Console.WriteLine("Wecome to the Quiz! There will be a series of 10 MCQ questions to check you GK.");
Console.WriteLine("Kindly provide your first name here :");
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
string fName = Console.ReadLine();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
Console.WriteLine($"Okay! {fName}, be ready for the questions. One point for each correct answer and no negative mark.");
AskQuestion("1. Which of these is the capital of France?", "Berlin", "Madrid", "Paris", "Rome", "C");
AskQuestion("2. Which planet is known as the Red Planet?", "Venus", "Mars", "Jupiter", "Mercury", "B");
AskQuestion("3. Who wrote the play Romeo and Juliet?", "William Shakespeare", "Charles Dickens", "Jane Austen", "Mark Twain", "A");
AskQuestion("4. What is the largest Ocean on Earth?", "Atlantic Ocean", "Indian Ocean", "Arctic Ocean", "Pacific Ocean", "D");
AskQuestion("5. What gas do plants absorb during photosynthesis?", "Oxygen", "Carbon Dioxide", "Nitrogen", "Hydrogen", "B");
AskQuestion("6. Which country is known as the Land of the Rising Sun?", "Japan", "China", "Thailand", "South Korea", "A");
AskQuestion("7. What is the hardest natural substance on Earth?", "Gold", "Iron", "Diamond", "Quartz", "C");
AskQuestion("8. Who was the first person to walk on the Moon?", "Yuri Gagarin", "Neil Armstrong", "Buzz Aldrin", "Michael Collins", "B");
AskQuestion("9. Which continent is the largest by land area?", "Africa", "Asia", "North America", "Europe", "B");
AskQuestion("10. What is the main source of energy for the Earth?", "Moon", "Wind", "Sun", "Water", "C");
Console.WriteLine($"Your score is {score}");