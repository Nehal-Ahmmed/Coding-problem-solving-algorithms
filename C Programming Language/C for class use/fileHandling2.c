#include<stdio.h>
int main(){

    char filename[100];
    FILE *file;
    int lineCount=0;

    printf("enter the file's name: ");
    scanf("%[^\n]s",&filename);

    file=fopen(filename,"r");

    char ch;
    while((ch=fgetc(file))!=EOF){
        if(ch=='\n'){
            lineCount++;
        }
    }

    fclose(file);

    printf("total number of lines: %d",lineCount);

}