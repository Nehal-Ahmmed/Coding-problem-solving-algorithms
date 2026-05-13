#include<stdio.h>
int main()
{
    int a;
    printf("Enter a number=");
    scanf("%d", &a);
    if(a%2==0){
        printf("The number %d is \'EVEN NUMBER\'",a);

    }
    else{
        printf("The number %d is \'Odd NUMBER\'",a);
    }
    return 0;

}