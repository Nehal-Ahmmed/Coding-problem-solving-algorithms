#include <stdio.h>

struct performance {
    int type; 
    int id;
    int goals[3];      
    int saves[3];      
    int wrongDec[3];   
    int totalcon;      
};

int fmembers = 0;
int gmembers = 0;
int rmember = 0;

struct performance fplayer[10];
struct performance goalkeper[3];
struct performance refr[3];


void Sorting(struct performance arr[], int s);

void forwardPlayer() {
    
    fplayer[fmembers].type = 1;
    printf("Forward player ID: ");
    scanf("%d", &fplayer[fmembers].id);

    printf("Enter 3 match-wise goals : ");
    fplayer[fmembers].totalcon = 0;
    for (int i = 0; i < 3; i++) {
        scanf("%d", &fplayer[fmembers].goals[i]);
        fplayer[fmembers].totalcon += fplayer[fmembers].goals[i];
    }

    fmembers++;
}

void goalkeeper() {
    if (gmembers >= 3) {
        printf("Cannot add more goalkeepers.\n");
        return;
    }

    goalkeper[gmembers].type = 2;
    printf("Goalkeeper ID: ");
    scanf("%d", &goalkeper[gmembers].id);

    printf("Enter 3 saves made (match-wise): ");
    goalkeper[gmembers].totalcon = 0;
    for (int i = 0; i < 3; i++) {
        scanf("%d", &goalkeper[gmembers].saves[i]);
        goalkeper[gmembers].totalcon += goalkeper[gmembers].saves[i];
    }

    gmembers++;
}

void ref() {
    refr[rmember].type = 3;
    printf("Referee ID: ");
    scanf("%d", &refr[rmember].id);

    printf("Enter 3 wrong decisions (match-wise): ");
    refr[rmember].totalcon = 0;
    for (int i = 0; i < 3; i++) {
        scanf("%d", &refr[rmember].wrongDec[i]);
        refr[rmember].totalcon += refr[rmember].wrongDec[i];
    }

    rmember++;
}

//sorting 
void Sorting(struct performance arr[], int s) {
    for (int i = 0; i < s - 1; i++) {
        for (int j = 0; j < s - i - 1; j++) {
            if (arr[j].totalcon < arr[j + 1].totalcon) {
                struct performance temp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = temp;
            }
        }
    }
}

// Display the rankings
void listItems() {
    Sorting(fplayer, fmembers);
    Sorting(goalkeper, gmembers);
    Sorting(refr, rmember);

    printf("\n=======================\n");
    printf("Forward Rankings:\n");
    printf("Rank | ID  | Match 1 | Match 2 | Match 3 | Total Goals\n");
    printf("--------------------------------------------------------\n");
    for (int i = 0; i < fmembers; i++) {
        printf("%-4d | %-3d | %-7d | %-7d | %-7d | %-12d\n",
            i + 1,
            fplayer[i].id,
            fplayer[i].goals[0],
            fplayer[i].goals[1],
            fplayer[i].goals[2],
            fplayer[i].totalcon);
    }

    printf("\n=======================\n");
    printf("Goalkeeper Rankings:\n");
    printf("Rank | ID  | Match 1 | Match 2 | Match 3 | Total Saves\n");
    printf("--------------------------------------------------------\n");
    for (int i = 0; i < gmembers; i++) {
        printf("%-4d | %-3d | %-7d | %-7d | %-7d | %-12d\n",
            i + 1,
            goalkeper[i].id,
            goalkeper[i].saves[0],
            goalkeper[i].saves[1],
            goalkeper[i].saves[2],
            goalkeper[i].totalcon);
    }

    printf("\n=======================\n");
    printf("Referee Rankings:\n");
    printf("Rank | ID  | Match 1 | Match 2 | Match 3 | Total Mistakes\n");
    printf("-----------------------------------------------------------\n");
    for (int i = 0; i < rmember; i++) {
        printf("%-4d | %-3d | %-7d | %-7d | %-7d | %-14d\n",
            i + 1,
            refr[i].id,
            refr[i].wrongDec[0],
            refr[i].wrongDec[1],
            refr[i].wrongDec[2],
            refr[i].totalcon);
    }
}

int main() {
    int onClick;

    do {
        printf("\nYour choice:\n");
        printf("1. Add forward player\n");
        printf("2. Add goalkeeper\n");
        printf("3. Add referee\n");
        printf("4. List Items\n");
        printf("5. Exit\n");
        printf("Which one? : ");
        scanf("%d", &onClick);

        switch (onClick) {
            case 1:
                forwardPlayer();
                break;
            case 2:
                goalkeeper();
                break;
            case 3:
                ref();
                break;
            case 4:
                listItems();
                break;
            case 5:
                printf("Exiting program.\n");
                return 0;
        }
    } while (onClick != 5);

    return 0;
}
