#include<stdio.h>//reverse digit
int main()
{
    int n;
    printf("Enter a number=");
    scanf("%d",&n);
    while(n>0){
        int p=n%10;
        printf("%d",p);
        n=n/10;
    }
    return 0;
}