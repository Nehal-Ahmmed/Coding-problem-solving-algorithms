#include<stdio.h>


struct performance{
    int type;
    int id;
    int goals[3];
    int saves[3];
    int wrongDec[3];
    int totalcon;
};

void Sorting(struct performance arr[], int s);


int fmembers=0;
int gmembers=0;
int rmember=0;

struct performance fplayer[10];
struct performance goalkeper[3];
struct performance refr[3];


void forwardPlayer(){
    fplayer[fmembers].type=1;
    printf("player id: ");
    scanf("%d",&fplayer[fmembers].id);
    printf("enter the 3 goals made by this player: ");
    for(int i=0; i<3; i++){
        scanf("%d",&fplayer[fmembers].goals[i]);
    }
    fplayer[fmembers].totalcon=0;
    for(int i=0; i<3; i++){
        fplayer[fmembers].totalcon+=fplayer[fmembers].goals[i];
    }
    fmembers++;
}




void goalkeeper(){
    goalkeper[gmembers].type=2;
    printf("player id: ");
    scanf("%d",&goalkeper[gmembers].id);
    printf("enter the 3 goals saved by the keeper: ");
    for(int i=0; i<3; i++){
        scanf("%d",&goalkeper[gmembers].saves[i]);
    }
    goalkeper[gmembers].totalcon=0;
    for(int i=0; i<3; i++){
        goalkeper[gmembers].totalcon+=goalkeper[gmembers].saves[i];
    }
    gmembers++;
}

void ref(){
    refr[rmember].type=3;
    printf("player id: ");
    scanf("%d",&refr[rmember].id);
    printf("enter the 3 wrong decisions by ref: ");
    for(int i=0; i<3; i++){
        scanf("%d",&refr[rmember].wrongDec[i]);
    }
    rmember++;
}

void  listItems(){

    Sorting(fplayer,10);
    Sorting(goalkeper,3);
    Sorting(refr,3);

    printf("serial\tplayers\t\tgoalkeepers\tref\n");
    for(int i=0; i<10; i++){
        printf("%d.\t",i+1);
        printf("%d\t\t",fplayer[i].id);
        printf("%d\t\t",goalkeper[i].id);
        printf("%d\n",refr[i].id);
    }

}

void Sorting(struct performance arr[],int s){
    for(int i=0; i<s-1; i++){
        for(int j=0; j<s-i-1; j++){
            if(arr[j].totalcon>arr[i].totalcon){
                struct performance temp=arr[j];
                arr[j]=arr[i];
                arr[i]=temp;
            }
        }
    }
}


int main(){

    int onClick;
    do {
        printf("\n Your choice: \n");
        printf("1.Add forward players scored 3 goals\n");
        printf("2.Add goalkeeper's scored 3 saves\n");
        printf("3.Add ref 3 worng dec\n");
        printf("4.List Items\n");
        printf("5. Exit\n");
        printf("which one? : ");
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
          break;
        }
      } while (onClick != 5);
    
      return 0;

}