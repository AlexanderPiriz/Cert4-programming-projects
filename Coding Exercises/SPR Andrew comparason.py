[8:16 PM] Andrew Brown
#Import random library - for Random numbers / Choices

import random
 
playAgain = "Y"

userScore = 0

computerScore = 0
 
#Display Welcome to SPR

print("Welcome to Scissors / Paper / Rock!!!!!!")
 
while playAgain == "Y":

    #GET userChoice

    userChoice = input("What do you want to choose (Scissors/Paper/Rock): ")
 
    #Generate computerChoice

    #computerChoice = random.randint(1, 10) #Generates a random number

    computerChoice = random.choice(['Scissors', 'Paper', 'Rock'])
 
    #Process game logic

    if userChoice == computerChoice:

        print("Draw")

    elif userChoice == "Scissors" and computerChoice == "Paper":

        print("User Won")

        userScore += 1

    elif userChoice == "Scissors" and computerChoice == "Rock":

        print("Computer Won")

        computerScore += 1

    elif userChoice == "Paper" and computerChoice == "Scissors":

        print("Computer Won")

        computerScore += 1

    elif userChoice == "Paper" and computerChoice == "Rock":

        print("User Won")

        userScore += 1

    elif userChoice == "Rock" and computerChoice == "Scissors":

        print("User Won")

        userScore += 1

    elif userChoice == "Rock" and computerChoice == "Paper": 

        print("Computer Won")

        computerScore += 1

    print("User Score: ", userScore)

    print("Computer Score: ", computerScore)

    playAgain = input("Do you want to play again (Y/N): ")
 
#End of Game

print("Thanks for playing!!!!")
 