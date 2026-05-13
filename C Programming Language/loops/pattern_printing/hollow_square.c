#include<stdio.h>
int main()
{
    int r;
    printf("Enter the number of rows=");
    scanf("%d",&r);
     int c;
    printf("Enter the number of columns=");//print the square-
// * * * * * * * * * * * * * * * * *
// *                               *
// *                               *
// *                               *
// *                               *
// *                               *
// * * * * * * * * * * * * * * * * *

    scanf("%d",&c);
    for(int i=1; i<=r; i++)
    {
        if(i==1 || i==r){
            for(int j=1; j<=c; j++){
                printf("* ");
            }
        }
        else{
            for(int j=1; j<=c; j++){
                if(j==1 || j==c){
                    printf("* ");
                }
                else printf("  ");
            }
        }
        printf("\n");
    }
}