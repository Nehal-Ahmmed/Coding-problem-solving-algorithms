#include<stdio.h>//an inmteger divisible by 5& 3.
int main ()
{
    int n;
    printf("num=");
    scanf("%d", &n);
    if(n%5==0){
        if(n%3==0){
            printf("divisible");
        }
    }
    else printf("not divisible");
    return 0;
}