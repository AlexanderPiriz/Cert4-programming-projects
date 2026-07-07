
#Import random library - for Random numbers/ Choices

import random

playAgain = "Y"

userScore = 0

computerScore = 0

# Display Welcome to SPR

print("Welcome to Scissors/Paper/Rock")

while playAgain == "Y":
    # GET userChoice
    userChoice = input("What do you want to choose (Scissors/Paper/Rock): ")
    # Generate computerChoice
    #computerChoice = random.randIt(1, 10) #Generates and random numner
    computerChoice =random.choice({"Scissors","Paper","Rock"})
    print ("computerChoice")
    #Proscess game logic
    # IF userChoice == computerChoice
    #         Display Draw
    if userChoice == computerChoice
        print("Draw")

    elif userChoice == "Scissors"and computerChoice == "Paper":
        print(" User Won")
        userScore += 1
    elif userChoice == "Scissors"and computerChoice == "Rock":
        print(" Computer Won")
        computerScore += 1
    elif userChoice == "Paper"and computerChoice == "Scissors":
        print(" Computer Won")
        computerScore += 1
    elif userChoice == "Paper"and computerChoice == "Rock":
        print(" User Won")
        userScore += 1
    elif userChoice == "Rock"and computerChoice == "Scissors":
        print(" User Won")
        userScore =+ 1
    elif userChoice == "Rock"and computerChoice == "Paper":
        print(" Computer Won")
        userScore =+ 1
       
    print("userScore", userScore)
    
    print("computerScore", computerScore)
   
   
      
    playAgain = input("Do you want to play again (Y/N)")
#End of game
print ("Thanks for Playing")
    



# ELIF userChoice == "Scissors" AND computerChoice == "Paper"
#         Display "User Won" 
# ELIF userChoice == "Scissors" AND computerChoice == "Rock"
#         Display "Computer Won" 
# ELIF userChoice == "Paper" AND computerChoice == "Scissors"
#         Display "Computer Won" 
# ELIF userChoice == "Paper" AND computerChoice == "Rock"
#         Display "User Won" 
# ELIF userChoice == "Rock" AND computerChoice == "Scissors"
#         Display "User Won" 
# ELIF userChoice == "Rock" AND computerChoice == "Paper"
#         Display "Computer Won"
#ENDIF

