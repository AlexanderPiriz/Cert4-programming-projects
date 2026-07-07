#open file to add user name and password
writeFile = open("accounts.txt" ,"a")


#Enter a Name (userName and password)
userName = input("Please enter a name: ")
password = input("Please enter a password:")
if len(password) <10:
        print("please enter minimum of 10 Characters")
else:
        print("Üser account created")
    
     
 
#Close file
writeFile.close()