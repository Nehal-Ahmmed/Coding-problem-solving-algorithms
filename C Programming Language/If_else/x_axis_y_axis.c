#include<stdio.h>
int main()
{
    int x, y;
    printf("(x, y)=");
    scanf("%d %d", &x, &y);
    if(y==0 && x!=0){
        printf("The point lies on the X-axis");
    }
    else if(x==0 && y!=0){
        printf("The point lies on the Y-axis");
    }
    else if(x==0 && y==0){
        printf("The point lies on the Origin");
    }
    else 
    printf("The point does not lie on any of axes or origin");
    return 0;
}