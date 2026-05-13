#include<stdio.h>

void swap(int* x, int* y){
    int temp;
    temp=*x;
    *x=*y;
    *y=temp;
    return;
}


int main()
{
    int x;
    printf("Enter x=");
    scanf("%d",&x);
     int y;
    printf("Enter y=");
    scanf("%d",&y);
    swap(&x, &y);
    printf("The swaped value is x=%d & y=%d",x,y);
return 0;
}