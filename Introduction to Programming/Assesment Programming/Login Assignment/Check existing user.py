#Open File
readFile = open("accounts.txt" ,"r")

#Get user name and password to check
userName = input("Please enter a name: ")
password = input("Please enter a password:")

#split lines
rows = readFile.read().splitlines()

userName.list = []
passowrd.list = []

#extract the columns

for row in rows:
    column = row.split(",")
    userNmae.append(column[0])
    password.append(column[1])
    
userNametoCheck = ""
passwordtoCheck = ""

print(len(userName))
print(len())
print(len(password))

inlist = "No"

#Loop through each name
for i in range(len(userName)):
    if userName[i] == userNametoCheck:
        print("User name already Exists")
        else
        print("User name dose not exist")


    