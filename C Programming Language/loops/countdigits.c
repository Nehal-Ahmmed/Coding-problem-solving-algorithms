#include<stdio.h>//count the digits of a number.
int main()
{
    int x;
    int count=0;
    printf("enter a number=");
    scanf("%d",&x);
    while(x>0){
        x=x/10;
        count++;
    }
    printf("numbe of digits =%d",count);
     return 0;
}