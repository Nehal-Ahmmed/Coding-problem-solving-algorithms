#include<stdio.h>//print this Ap 4 7 10 13 16 ......upto n th term
int main()
{
    int n;
    printf("Enter a number=");
    scanf("%d", &n);
    // for(int i=4; i<=(1+3*n) ; i=i+3)
    // {
    //     printf("%d ",i );
    // }
    int a=4;
    for(int i=1; i<=n; i++)
    {
        printf("%d ", a );
        a=a+3;
    }
    return 0;
}