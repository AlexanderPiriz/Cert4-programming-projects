#Open File
readFile = open("account.txt","r")

#Extract the Line
lines = readFile.read().splitlines()

for i in range(len):
    temp = lines[i].split(",")
    userName.append(temp[0])
    password.append(temp[1])
   
    
userNameToCheck = input("Enter user Name")
passwordToCheck = input ("Enter password asociated with account")
file_name = "account.txt"

if
check_username_in_file(username_to_check,file_name):
    print(f"Username
    '{username_to_check}; exists in the file.")
    else:
        print(f'Username
        '{username_to_check}" does not exist")

print(len(userName))
print(len())
print(len(password))

userNametoCheck = 
passwordToCheck = "Perry"
inList = "No"




#loop through each name
for i in range(len(userName)):
  if userName[i] == userNameToCheck:
    inList = "Yes"
    
if inList == "Yes" :
    print(userNameToCheck + "User Account Exists")
else:
    print(userNameToCheck + "User Account does not Exist")
         

#Set up empty lists (Columns)


#For each row
    #Get the columns


    #Assign each column to the lists