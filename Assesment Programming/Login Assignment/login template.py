def register():
    username = input("Please input the first 2 letters of your first name and your birth year: ")
    password = input("Please input your desired password: ")

    # Open the file in append mode
    with open("accountfile.txt", "a") as file:
        file.write(f"{username} {password}\n")

def login():
    # Prompt the user for login credentials
    entered_username = input("Please enter your username: ")
    entered_password = input("Please enter your password: ")

    # Read the file and check if the entered credentials match any registered account
    with open("accountfile.txt", "r") as check:
        for line in check:
            stored_username, stored_password = line.strip().split()
            if entered_username == stored_username and entered_password == stored_password:
                print("Login successful!")
                return True

    print("Invalid username or password. Please try again.")
    return False

# Example usage
register()  # Register a new user
login()     # Attempt login
