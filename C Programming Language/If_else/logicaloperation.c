#include<stdio.h>//take positive integer value &tell if it is divisible by 5 & 3.
int main()
{
    int n;
    printf("Enter a number=");
    scanf("%d", &n);
    if(n%5==0 || n%3==0){
        printf("divisible");
    }
    else {
        printf("not divisible ");
    }
    return 0;
}