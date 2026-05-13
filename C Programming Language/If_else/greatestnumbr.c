#include<stdio.h>
int main ()
{
    int a, b, c;
    printf("enter the values=");
    scanf("%d %d %d", &a ,&b, &c);
    if(a>b && a>c){
        printf("largest=%d",a );
    }
    if(a<b && b>c){
        printf("largest=%d",b );
    }
    else {
        printf("largest =%d",c);
    }
    return 0;
}
