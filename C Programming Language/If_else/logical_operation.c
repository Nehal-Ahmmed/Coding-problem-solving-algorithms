#include<stdio.h>
int main()
{
    int n;
    scanf("%d", &n);
    if (n<1000 && n>99){
        printf("it is a three digit number.");
    }
    else{
        printf("it is not a three digit number ");
    }

    return 0;
}