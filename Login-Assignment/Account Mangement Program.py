#Alexander Piriz Cert 4 IT (Programming) 
#Global Variables
accountsFileName = "accounts.txt"

#You will need a variable here to track if the user is logged in

user_input = "userName" #variable to compare user name entered and usernames in accounts file
loggedIn = "no" # Global variable used to determine if a user is logged in or not.

    


#Functions
def CreateNewUser():
    print("Create New User")
    #open file to add user name and password
    writeFile = open(accountsFileName ,"a")
   
    
#Enter a Name (userName and password)
    userName = input("Please enter a name: ")
    password = input("Please enter a password:")

    if len(password) <10:
        print("please enter minimum of 10 Characters")
    else:
        print("User Account Created")
        
        writeFile.write(userName + "," + password+"\n")
    
    
#Close file
    writeFile.close()
    return

def ExistingUserLogIn():
    print("Existing User Log In")
    
    #Open File
    readFile = open(accountsFileName ,"r")

    #set up empty list (columns)
    lines = readFile.read().splitlines()
    fileuserName = []
    filepassword = []

    #Assign Columns to lists
    for line in lines:
        
        fileuserName.append(line.split(",")[0])
        filepassword.append(line.split(",")[1])
        
    #.............
    
    #Get user name to serch
    userName = input ("Ënter user name")
    password = input ("Enter user password")
    
    global loggedIn
    print(userName)
    for i in range (len(fileuserName)):
        if fileuserName[i] == userName and filepassword[i] == password:
            print("You are Logged in")
            loggedIn = "Yes"
    #Get total number of users        
    lines = len(fileuserName.readlines())
    print("total Number of Users:",lines)
    

    
    return
    #Existing user login

def ViewExistingAccounts():
    print("View Existing Accounts")
    #View user names
    #Open File
    readFile = open(accountsFileName ,"r")

    #set up empty list (columns)
    userName = []

    #Extract the Line
    lines = readFile.read().splitlines()
            

    for i in range(len(lines)):
        temp = lines[i].split(",")
        userName.append(temp[0])

    if loggedIn == "Yes":
        for i in range(len(userName)):
            print(i+1,userName[i])
 
#     temp = lines[0].split(",")
#     userName.append(temp[0])

    readFile.close()
    return


#Main Program
selection = 0
while selection != 4:
    # Display Menu
    #   Display Title - (Title of Menu)
    print("")
    print("------------")
    print("Accounts Management Program")
    #   List the options - (Enumerate - Add numbers or characters)
    print("1 - Create New User")
    print("2 - Existing User Login")
    print("3 - View Existing Accounts")
    print("4 - Quit")
    # 
    # Ask for a choice
    #   Get the choice from the user - (numbers or letters)
    #   (Future - check that the choice is valid)
    selection = int(input("What do you choose? "))
    # Confirm input
    #print("Selection received is: ", Selection)
    # 
    # Act on the choice
    #   Determine option chosen
    #     IF option 1 THEN
    #       Perform Option 1
    #     ELIF option 2 THEN
    #       Do Option 2
    #     ELSE
    #       Do option 3
    if selection == 1:
        CreateNewUser()
    elif selection == 2:
        ExistingUserLogIn()
    elif selection == 3:
        ViewExistingAccounts()
    elif selection == 4:
        print("Quitting")
    else:
        print("Error - Choose from 1, 2, 3 or 4")

