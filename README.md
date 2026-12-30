# Programming Challenges

My collection of coding challenges, from Hello World to things that will probably break me.

## Structure
```
programming-challenges/
├── README.md
├── Challenges.ods         # master list of all challenges
├── progress.md            # auto-generated, do not edit
└── challenges/
    └── 001-hello-world/
        ├── README.md      # goal and requirements
        ├── cpp/
        ├── java/
        └── csharp/
```
A language folder only exists once I've started a solution in it.

## Progress
[`progress.md`](progress.md) shows the list and progress of every challenge listed in [`Challenges.ods`](Challenges.ods), in Markdown form. It is generated automatically, so make changes in the `.ods` file, not in `progress.md`.

## Adding a Challenge
1. Create `challenges/NNN-challenge-name/`.
2. Copy an existing challenge `README.md` into it and edit it.
3. Add a subfolder for each language as you start it.
4. Add a row to the table above.

## Status
Each challenge is marked **Not Started**, **In Progress**, **Completed**, **Paused** or **Abandoned**.
