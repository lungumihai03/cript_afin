# Affine Cipher Application

## Overview
This application is a Windows Forms-based tool developed in C# that implements the Affine Cipher, a monoalphabetic substitution cipher. It allows users to encrypt and decrypt text using a pair of keys (a and b) and a customizable alphabet. The application provides a simple graphical interface for inputting text, keys, and an optional custom alphabet, making it accessible for educational or cryptographic purposes.

## Features
- **Encryption and Decryption**: Encrypts and decrypts text using the Affine Cipher algorithm with user-specified keys (a and b).
- **Custom Alphabet**: Supports a default alphabet (A-Z) or a user-defined alphabet for flexibility.
- **Input Validation**: Checks for valid key inputs and displays error messages for invalid inputs (e.g., non-invertible key 'a').
- **User-Friendly Interface**: Includes text boxes for input, output, and keys, with a checkbox to enable custom alphabet input.
- **Error Handling**: Gracefully handles exceptions, such as invalid key values or empty alphabet inputs.

## Usage
1. **Run the Application**: Launch the application in a Windows environment with the .NET Framework installed.
2. **Input Text**: Enter the text to encrypt or decrypt in the input text box.
3. **Specify Keys**: Provide integer values for keys 'a' and 'b' in their respective text boxes. Ensure 'a' is coprime with the alphabet length (e.g., 26 for A-Z).
4. **Optional Custom Alphabet**: Check the custom alphabet checkbox to input a custom alphabet. By default, it uses A-Z.
5. **Encrypt/Decrypt**: Click the "Encrypt" or "Decrypt" button to process the input text. The result will appear in the output text box.
6. **View Results**: The output label indicates whether the result is encrypted or decrypted text. Errors (e.g., invalid keys) are displayed via message boxes.
