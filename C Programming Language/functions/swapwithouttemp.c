#include<stdio.h>
int main()
{
    int x;
    printf("Enter x=");
    scanf("%d",&x);
     int y;
    printf("Enter y=");
    scanf("%d",&y);
    x=x+y;
    y=x-y;
    x=x-y;
    printf("The swaped value is x=%d & y=%d",x,y);
return 0;
}