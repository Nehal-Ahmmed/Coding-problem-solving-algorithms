#include<stdio.h>
int main()
{
    int x;
    printf("Enter x=");
    scanf("%d",&x);
     int y;
    printf("Enter y=");
    scanf("%d",&y);
    int temp=x;
    x=y;
    y=temp;
    printf("The swaped value is x=%d & y=%d",x,y);
return 0;
}