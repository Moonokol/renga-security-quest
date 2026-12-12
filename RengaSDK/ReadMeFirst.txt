Dear Renga SDK users,

The Renga SDK has the following structure:

\                               - Root SDK directory
|__ \С++
|   |__ \Include
|       |__ \Renga              - Contains C++ header files for C++ plugins
|
|__ \Net                        - Contains .NET assemblies for .NET plugins
|
|__ \Samples
|   |__ \С++                    - Contains C++ samples
|   |   |__ \Sample Name        - A range of Visual Studio C++ project samples
|   |   |   |__ Sample.rndesc   - Example of a plugin description file
|   |   |__ Samples.sln         - Visual Studio solution with the sample projects
|   |  
|   |__ \С#                     - Contains C# samples
|   |    |__ \Sample Name       - A range of Visual Studio C# project samples
|   |    |   |__ Sample.rndesc  - Example of a plugin description file
|   |    |__ Samples.sln        - Visual Studio solution with the sample projects
|   |
|   |__ \Python
|        |__ SampleName.py      - Contains python sample script
|
|__ \tlb
    |__ RengaCOMAPI.tlb         - A type library file with the available API COM types
|__ \Docs                       - Documentation contents
|__ GetStarted.html             - Reference for Renga plugin system
|__ ReadMeFirst.txt             - This document


Please refer to GetStarted.html for the detailed description of Renga plugin system and instructions on how to make your own extensions for Renga.

If you have any comments or questions, please do not hesitate to contact us (https://sd.ascon.ru/).

Sincerely,
Renga team
