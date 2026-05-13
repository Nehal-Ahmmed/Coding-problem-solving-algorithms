#include<stdio.h>//1 3 5 7 9.....nth
int main(){
    int n;
    printf("enter term number=");
    scanf("%d", &n);
    // for(int i=1; i<=(2*n-1) ; i++)
    // {
    //     printf("%d ", i);

    // }
    for(int a=1, i=1; i<=n; i++){
        printf("%d ",a);
        a=a+2;
    }
    return 0;
}