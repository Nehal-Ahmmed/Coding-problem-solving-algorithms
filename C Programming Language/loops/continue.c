#include<stdio.h>//1 3 5 7 9 ......n
int main()
{
     int n=100;
     for(int i=1; i<=n; i++){
        if(i%2==0){
            continue;
        }
        printf("%d ",i);
     }

}