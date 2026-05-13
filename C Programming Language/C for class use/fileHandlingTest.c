#include<stdio.h>
int main(){
    FILE *num,*even,*odd;

    num=fopen("num.txt","r");
    even=fopen("even.txt","w");
    odd=fopen("odd.txt","w");

    int n;
    while(fscanf(num,"%d",&n)!=EOF){
        if(n%2==0){
            fprintf(even,"%d\n",n);
        } else{
            fprintf(odd,"%d\n",n);
        }

    }
    fclose(num);
    fclose(even);
    fclose(odd);

}