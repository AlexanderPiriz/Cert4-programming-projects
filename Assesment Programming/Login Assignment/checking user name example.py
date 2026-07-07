def check_username_in_file(username, filename):
    try:
        with open(filename, 'r') as file:
            for line in file:
                if line.strip() == username:
                    return True
        return False
    except FileNotFoundError:
        print(f"File '{filename}' not found.")
        return False

# Example usage
username_to_check = input("Enter a username to check: ")
file_name = "accounts.txt"

if check_username_in_file(username_to_check, file_name):
    print(f"Username '{username_to_check}' exists in the file.")
else:
    print(f"Username '{username_to_check}' does not exist in the file.")